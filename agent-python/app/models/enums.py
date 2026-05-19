from enum import StrEnum


class IntentType(StrEnum):
    START_FLOW = "StartFlow"
    ANSWER_CURRENT_STEP = "AnswerCurrentStep"
    UPDATE_FIELD = "UpdateField"
    ASK_STATUS = "AskStatus"
    CANCEL_FLOW = "CancelFlow"
    UPLOAD_ATTACHMENT = "UploadAttachment"
    UPLOAD_PAYMENT_PROOF = "UploadPaymentProof"
    ASK_QUESTION = "AskQuestion"
    HUMAN_REVIEW = "HumanReview"
    UNKNOWN = "Unknown"


class DecisionType(StrEnum):
    RESPOND = "Respond"
    CALL_TOOL = "CallTool"
    ASK_CLARIFICATION = "AskClarification"
    REQUEST_HUMAN_REVIEW = "RequestHumanReview"


class ToolName(StrEnum):
    START_FLOW = "StartFlow"
    ADVANCE_FLOW = "AdvanceFlow"
    UPDATE_FIELD = "UpdateField"
    GET_SUBMISSION_STATUS = "GetSubmissionStatus"
    REQUEST_HUMAN_REVIEW = "RequestHumanReview"
