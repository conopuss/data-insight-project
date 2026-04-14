import matplotlib
matplotlib.use("Agg")
import base64
import io
import matplotlib.pyplot as plt
from fastapi import  FastAPI
import pandas as pd
import numpy as np
import sqlite3
import os
from starlette.responses import StreamingResponse

app = FastAPI()
dirname = os.path.dirname(__file__)

db_path = os.getenv(
    "DB_PATH",
    os.path.abspath(
        os.path.join(dirname, "..", "DataInsightApp", "DataInsightApp", "app.db")
    )
)

# 🔥 kontrol ekleyelim (çok iyi pratik)
if not os.path.exists(db_path):
    raise Exception(f"Database not found at: {db_path}")

con = sqlite3.connect(db_path)
df = pd.read_sql("SELECT * from SalesRecords", con)
df['Revenue'] = pd.to_numeric(df['Revenue'])
df['Date'] = pd.to_datetime(df['Date'], format='%Y-%m-%d %H:%M:%S', errors='coerce')

df['City'] = df['City'].replace('Reykjavík', 'Reykjavik')
df['City'] = df['City'].replace('Kópavogur', 'Kopavogur')
df['City'] = df['City'].replace('Hafnarfjörður', 'Hafnarfjordur')

@app.get("/city-kpi")
def read_root():
    result = df.groupby('City').agg(Customers=('CustomerID','nunique'),
                                    TotalRevenue=('Revenue','sum'),
                                    AvgRevenue=('Revenue','mean'))
    result['AvgRevenue'] = result['AvgRevenue'].round(2)

    return result.reset_index().to_dict(orient='records')

@app.get("/cust-kpi")
def read_root():
    result = df.groupby('CustomerID').agg(
        TotalRevenue=('Revenue','sum')
    ).sort_values('TotalRevenue',ascending=False)
    return  result.reset_index().to_dict(orient='records')

@app.get('/outlier')
def read_root():
    q1 = df['Revenue'].quantile(0.25)
    q3 = df['Revenue'].quantile(0.75)
    iqr = q3 - q1
    lower_bound = q1 - 1.5 * iqr
    upper_bound = q3 + 1.5 * iqr
    result = df[(df['Revenue'] < lower_bound) | (df['Revenue'] > upper_bound)]

    return result.reset_index().to_dict(orient='records')

@app.get('/share')
def read_root():
    for_city = df.groupby('City')['Revenue'].sum()
    perc = (for_city / for_city.sum()) * 100
    result = pd.DataFrame({'Revenue': for_city, 'Percentage': perc.round(2)})
    return result.reset_index().to_dict(orient='records')

@app.get('/trend-monitor')
def read_root():
    df_sorted = df.sort_values('Date')
    df_sorted['Previous'] = df_sorted['Revenue'].shift(1)
    df_sorted['Alert'] = df_sorted['Revenue'] < (0.5 * df_sorted['Previous'])
    df_sorted['Spike'] = df_sorted['Revenue'] > (1.5 * df_sorted['Previous'])

    df_sorted = df_sorted.replace([float('inf'), -float('inf')],None)
    df_sorted = df_sorted.replace({pd.NA:None,float('nan'):None})

    return df_sorted.reset_index(drop=True).to_dict(orient='records')


@app.get("/city-chart")
def get_chart():
    result = df.groupby('City').agg(
        Customers=('CustomerID','nunique'),
        TotalRevenue=('Revenue','sum'),
        AvgRevenue=('Revenue','mean')
    )

    result['AvgRevenue'] = result['AvgRevenue'].round(2)

    x = np.arange(len(result.index))
    width = 0.35

    fig, ax = plt.subplots(figsize=(6, 4))

    ax.bar(x, result['TotalRevenue'], width, label='Total Revenue')
    ax.bar(x + width, result['AvgRevenue'], width, label='Avg Revenue')

    ax.set_xticks(x)
    ax.set_xticklabels(result.index)

    ax.set_title("City KPI")
    ax.grid(axis='y', linestyle='--', alpha=0.7)
    ax.legend()

    plt.tight_layout()

    buf = io.BytesIO()
    plt.savefig(buf, format='png')
    buf.seek(0)
    plt.close()

    return StreamingResponse(buf, media_type="image/png")


@app.get("/cust-chart")
def get_cust_chart():

    cust_KPI = df.groupby('CustomerID').agg(
        TotalRevenue=('Revenue','sum')
    ).sort_values('TotalRevenue', ascending=False).head(10)

    cust_KPI.index = cust_KPI.index.astype(str)

    fig, ax = plt.subplots(figsize=(6,4))

    ax.barh(cust_KPI.index, cust_KPI['TotalRevenue'])

    ax.set_title("Top 10 Customers by Revenue")
    ax.grid(axis='x', linestyle='--', alpha=0.7)
    ax.invert_yaxis()

    plt.tight_layout()

    buf = io.BytesIO()
    plt.savefig(buf, format='png')
    buf.seek(0)
    plt.close()

    return StreamingResponse(buf, media_type="image/png")

@app.get('/outlier-boxplot')
def get_outlier_boxplot():

    fig, ax = plt.subplots(figsize=(6, 4))

    ax.boxplot(
        df['Revenue'],
        patch_artist=True,
        boxprops=dict(facecolor='lightblue'),
        medianprops=dict(color='red', linewidth=2),
        whiskerprops=dict(color='gray'),
        capprops=dict(color='gray'),
        flierprops=dict(marker='o', markerfacecolor='orange', markersize=5)
    )

    ax.set_title("Revenue Outliers")
    ax.set_ylabel("Revenue")

    ax.grid(axis='y', linestyle='--', alpha=0.7)

    buf = io.BytesIO()
    plt.savefig(buf, format='png')
    buf.seek(0)
    plt.close()

    return StreamingResponse(buf, media_type='image/png')


@app.get('/share-pie')
def get_market_share():
    for_city = df.groupby('City')['Revenue'].sum()
    perc = (for_city / for_city.sum()) * 100
    city_share = pd.DataFrame({'Revenue': for_city, '%': perc.round(2)})

    fig, ax = plt.subplots(figsize=(6, 4))
    ax.pie(
        city_share['%'],
        labels=city_share.index,
        autopct='%1.1f%%',
        wedgeprops=dict(width=0.4)
    )

    ax.set_title("Market Share by City")

    buf = io.BytesIO()
    plt.savefig(buf, format='png')
    buf.seek(0)
    plt.close()

    return StreamingResponse(buf, media_type='image/png')



import matplotlib
matplotlib.use("Agg")

@app.get('/revenue-scatter')
def get_revenue_scatter():
    df_sorted = df.sort_values('Date').copy()
    df_sorted = df_sorted.dropna(subset=['Date', 'Revenue'])

    df_sorted['Previous'] = df_sorted['Revenue'].shift(1)
    df_sorted['Alert'] = df_sorted['Revenue'] < (0.5 * df_sorted['Previous'])
    df_sorted['Spike'] = df_sorted['Revenue'] > (1.5 * df_sorted['Previous'])

    fig, ax = plt.subplots(figsize=(8, 5))

    ax.plot(df_sorted['Date'], df_sorted['Revenue'], linestyle='dotted', label='Revenue')

    ax.scatter(
        df_sorted.loc[df_sorted['Spike'], 'Date'],
        df_sorted.loc[df_sorted['Spike'], 'Revenue'],
        label='Spike'
    )

    ax.scatter(
        df_sorted.loc[df_sorted['Alert'], 'Date'],
        df_sorted.loc[df_sorted['Alert'], 'Revenue'],
        label='Drop'
    )

    ax.set_title("Revenue Trend with Alerts")
    ax.grid(axis='y', linestyle='--', alpha=0.7)
    ax.legend()

    fig.autofmt_xdate()
    fig.tight_layout()

    buf = io.BytesIO()
    fig.savefig(buf, format='png', bbox_inches='tight')
    buf.seek(0)
    plt.close(fig)

    return StreamingResponse(buf, media_type='image/png')

