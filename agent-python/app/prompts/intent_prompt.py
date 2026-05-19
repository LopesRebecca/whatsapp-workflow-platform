INTENT_PROMPT = """
Classifique a intencao da mensagem em exatamente uma das opcoes:
StartFlow, AnswerCurrentStep, UpdateField, AskStatus, CancelFlow,
UploadAttachment, UploadPaymentProof, AskQuestion, HumanReview, Unknown.
Retorne apenas JSON com intent, confidence e reasoning.
""".strip()
