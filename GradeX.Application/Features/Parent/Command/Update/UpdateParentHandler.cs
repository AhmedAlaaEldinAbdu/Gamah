using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using System.Globalization;

namespace GradeX.Application.Features.Parent.Command.Update
{
    public class UpdateParentHandler(
        IUnitOfWork _unitOfWork, IMediator _mediator, IUploadService _uploadService, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<UpdateParentCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(UpdateParentCommand request, CancellationToken cancellationToken)
        {
            var parent = _unitOfWork.Repository<Domain.Entities.Parents.Parent>().GetAllAsTracking(x => x.UserId == request.Id).FirstOrDefault();

            if (parent == null)
            {
                return ResponseResult<GetParentByIdDto>.Error(_localizer["NOT_FOUND"]);
            }
            double? lat = null;
            double? lng = null;

            if (!string.IsNullOrEmpty(request.Latitude))
            {
                lat = double.Parse(request.Latitude, CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrEmpty(request.Longitude))
            {
                lng = double.Parse(request.Longitude, CultureInfo.InvariantCulture);
            }
            parent.User.FullName = request.FullName;
            parent.User.LKCountryId = request.LKCountryId;
            parent.PostalCode = request.PostalCode;
        //    parent.NationalityId = request.NationalityId;
            parent.User.appLanguage = request.appLanguage;
            parent.User.userType = request.UserType;
            parent.User.RegionId = request.RegionId;
            parent.User.CityId = request.CityId;
            parent.User.DistrictName = request.DistrictName;
            parent.User.StreetName = request.StreetName;
            parent.User.BuildingNumber = request.BuildingNumber;
            parent.User.Latitude = lat;
            parent.User.Longitude = lng;
            parent.User.LocationUrl = request.LocationUrl;
            parent.RelationshipType = request.RelationshipType;
            parent.IdentityType = request.IdentityType;
            
            if (request.PictureProfile != null)
            {
                parent.PictureProfilePath = await _uploadService.UploadImageAsync(
                    request.PictureProfile,
                    $"Parent/{request.PictureProfile.Name}/Files"
               );
            }

            if (request.EducationalCustody != null)
            {
                parent.EducationalCustodyPath = await _uploadService.UploadImageAsync(
                    request.EducationalCustody,
                    $"Parent/{request.EducationalCustody.Name}/Files"
               );
            }

            if (request.ElectronicSignature != null)
            {
                parent.ElectronicSignature = await _uploadService.UploadFileSmartAsync(
                    request.ElectronicSignature, $"Parent/Files"
               );
            }

            await _unitOfWork.Repository<Domain.Entities.Parents.Parent>().UpdateAsync(parent);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = await _mediator.Send(new GetParentByIdQuery { Id = parent.UserId });

            return ResponseResult<GetParentByIdDto>.Success(response.Data, _localizer["ADDED_SUCCESSFULY"]);
        }
    }
}