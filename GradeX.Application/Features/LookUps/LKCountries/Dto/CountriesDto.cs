using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class CountriesDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string CountryCode { get; set; }
    public string AreaCode { get; set; }
    public string flag { get; set; }
    public List<Regiondtos> Regions { get; set; } = new List<Regiondtos>();

}
public class Regiondtos
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public List<Citydtos> Cities {  get; set; } = new List<Citydtos>();
}
public class Citydtos
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}