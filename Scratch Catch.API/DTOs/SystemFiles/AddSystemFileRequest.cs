namespace Scratch_Catch.API.DTOs.SystemFiles {
    public class AddSystemFileRequest {
        public string Kind { get; set; }
        public IFormFile File { get; set; }
    }
}
