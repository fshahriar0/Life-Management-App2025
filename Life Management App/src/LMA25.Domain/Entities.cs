using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LMA25.Domain;
public static class IdHash { public static string Of(params string[] parts){ using var sha=SHA256.Create(); var bytes=Encoding.UTF8.GetBytes(string.Join("|",parts)); return Convert.ToHexString(sha.ComputeHash(bytes))[..16]; } }
public class Note{ public Guid Id{get;set;}=Guid.NewGuid(); public string Title{get;set;}=""; public string Content{get;set;}=""; public DateTime CreatedUtc{get;set;}=DateTime.UtcNow; public List<string> Tags{get;set;}=new(); public string HashId=>IdHash.Of(Title,CreatedUtc.ToString("O")); }
public class WeatherSnapshot{ public Guid Id{get;set;}=Guid.NewGuid(); public DateTime TakenUtc{get;set;}=DateTime.UtcNow; public double Latitude{get;set;} public double Longitude{get;set;} public string Summary{get;set;}=""; public double TempC{get;set;} public string HashId=>IdHash.Of(Latitude.ToString("F4"),Longitude.ToString("F4"),TakenUtc.ToString("O")); }
public class PhotoInfo{ public Guid Id{get;set;}=Guid.NewGuid(); public string FileName{get;set;}=""; public long SizeBytes{get;set;} public string? CameraModel{get;set;} public DateTime UploadedUtc{get;set;}=DateTime.UtcNow; public string HashId=>IdHash.Of(FileName,SizeBytes.ToString()); }
