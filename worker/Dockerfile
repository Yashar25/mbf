# FROM python:3.10-slim

# WORKDIR /app

# RUN apt-get update && apt-get install -y \
#     libgl1 libglib2.0-0 \
#     && rm -rf /var/lib/apt/lists/*

# COPY ./requirements.txt .

# RUN pip install --default-timeout=200 --retries=10 \
#     torch==2.3.1+cpu torchvision==0.18.1+cpu \
#     -f https://download.pytorch.org/whl/torch_stable.html

# RUN pip install --default-timeout=300 --retries=30 \
#     -i https://pypi.sharif.edu/simple \
#     --no-cache-dir -r requirements.txt

# COPY . .

# ENTRYPOINT ["python", "worker.py"]

FROM python:3.10-slim

WORKDIR /app

RUN apt-get update && apt-get install -y \
    libgl1 libglib2.0-0 \
    && rm -rf /var/lib/apt/lists/*

COPY requirements.txt .

# PyTorch (دست نخور، خوبه)
RUN pip install --default-timeout=200 --retries=10 \
    torch==2.3.1+cpu torchvision==0.18.1+cpu \
    -f https://download.pytorch.org/whl/torch_stable.html

# این خط رو عوض کردیم → PyPI اصلی + trusted-host برای دور زدن SSL
RUN pip install --default-timeout=300 --retries=30 \
    --trusted-host pypi.org \
    --trusted-host pypi.python.org \
    --trusted-host files.pythonhosted.org \
    --no-cache-dir -r requirements.txt

COPY . .

ENTRYPOINT ["python", "worker.py"]