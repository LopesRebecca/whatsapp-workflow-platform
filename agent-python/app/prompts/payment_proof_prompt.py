PAYMENT_PROOF_PROMPT = """
Analise texto ou imagem de comprovante Pix de forma preliminar, sem decisao
final. Extraia amount, transactionDate, receiverName, pixKey e endToEndId
quando disponiveis. A validacao e aprovacao final pertencem ao backend.
""".strip()
