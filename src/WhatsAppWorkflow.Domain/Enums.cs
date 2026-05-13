namespace WhatsAppWorkflow.Domain;

public enum FlowStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum FlowStepType
{
    Text = 0,
    Select = 1,
    Number = 2,
    Date = 3,
    FileUpload = 4,
    ImageUpload = 5,
    PixProofUpload = 6,
    Confirmation = 7,
    AgentHandoff = 8
}

public enum FlowExecutionStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
    Failed = 4
}

public enum SubmissionStatus
{
    Draft = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}

public enum ConversationStatus
{
    Active = 0,
    WaitingForHuman = 1,
    Closed = 2
}

public enum AttachmentType
{
    Document = 0,
    Image = 1,
    PixProof = 2,
    Audio = 3
}

public enum PaymentStatus
{
    Pending = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}

public enum PaymentValidationStatus
{
    Pending = 0,
    Valid = 1,
    Invalid = 2,
    ManualReview = 3
}

public enum AgentIntentType
{
    Unknown = 0,
    SmallTalk = 1,
    DataCollection = 2,
    HandoffRequest = 3,
    FAQ = 4,
    StatusInquiry = 5
}
