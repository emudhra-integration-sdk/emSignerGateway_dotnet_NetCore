namespace emsignerGatewayNetcore.model
{
    public class emSignerResponse
    {
        public Status Status { get; set; }
        public string ErrorMessage { get; set; }
    }

    public enum Status
    {
        Failed = 2,
        Success = 1
    }
}

