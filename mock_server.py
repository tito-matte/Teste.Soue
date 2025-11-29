import fastapi

app = fastapi.FastAPI()

@app.post("/fastpay")
async def process_fastpay_payment(payment_data: dict):
    # Mock processing logic for FastPay
    return {"id": "FP-884512", "status": "approved", "status_detail": "Pagamento aprovado"}

@app.post("/securepay")
async def process_securepay_payment(payment_data: dict):
    # Mock processing logic for SecurePay
    return {"transaction_id": "SP-992233", "result": "success", "description": "Pagamento realizado com sucesso"}

if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)