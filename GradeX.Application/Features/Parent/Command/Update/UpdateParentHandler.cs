using GradeX.Application.Common.Response;
using GradeX.Application.Features.Parent.Command.Registration;
using GradeX.Application.Features.Parent.Dto;
using GradeX.Application.Features.Parent.Query.GetById;
using GradeX.Application.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Parent.Command.Update
{
    public class UpdateParentHandler(IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<UpdateParentCommand, ResponseResult<GetParentByIdDto>>
    {
        public async Task<ResponseResult<GetParentByIdDto>> Handle(UpdateParentCommand request, CancellationToken cancellationToken)
        {
                var parent = _unitOfWork.Repository<Domain.Entities.Parents.Parent>().GetAllAsTracking(x=>x.UserId==request.Id).FirstOrDefault();

            if (parent == null) 
            {
                return ResponseResult<GetParentByIdDto>.Error("NOT_FOUND");
            }
            parent.User.FullName = request.FullName;
            parent.User.LKCountryId = request.LKCountryId;
            parent.User.appLanguage = request.appLanguage;
            parent.User.userType = request.UserType;
            parent.User.RegionId = request.RegionId;
            parent.User.CityId = request.CityId;
            parent.User.DistrictName = request.DistrictName;
            parent.User.StreetName = request.StreetName;
            parent.User.BuildingNumber = request.BuildingNumber;
            parent.User.Latitude = request.Latitude;
            parent.User.Longitude = request.Longitude;
            parent.User.LocationUrl = request.LocationUrl;

            await _unitOfWork.Repository<Domain.Entities.Parents.Parent>().UpdateAsync(parent);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response =await _mediator.Send(new GetParentByIdQuery { Id = parent.UserId });

            return ResponseResult<GetParentByIdDto>.Success(response.Data, "ADDED_SUCCESSFULY");
        }
    }

}