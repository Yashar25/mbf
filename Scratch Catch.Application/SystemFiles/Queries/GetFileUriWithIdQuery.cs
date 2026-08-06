namespace Scratch_Catch.Application.SystemFiles.Queries;
public sealed record GetFileUriWithIdQuery (Guid Id) : IQuery<SystemFileResponse>;
