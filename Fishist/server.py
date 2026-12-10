import sqlite3
from flask import Flask, request, jsonify, send_from_directory

app = Flask(__name__, static_folder='.')

DB_HOST = 'localhost'
DB_PORT = 5432
DB_NAME = 'fishist'
DB_USER = 'postgres'
DB_PASSWORD = '123'

USE_POSTGRES = False

def try_init_postgres():
    global USE_POSTGRES
    try:
        import psycopg2
        from psycopg2.extensions import ISOLATION_LEVEL_AUTOCOMMIT

        conn = psycopg2.connect(
            dbname='postgres',
            user=DB_USER,
            password=DB_PASSWORD,
            host=DB_HOST,
            port=DB_PORT,
            connect_timeout=2
        )
        conn.set_isolation_level(ISOLATION_LEVEL_AUTOCOMMIT)
        cur = conn.cursor()
        cur.execute("SELECT 1 FROM pg_database WHERE datname = %s", (DB_NAME,))
        if not cur.fetchone():
            cur.execute(f'CREATE DATABASE {DB_NAME}')
        cur.close()
        conn.close()

        conn = psycopg2.connect(
            dbname=DB_NAME,
            user=DB_USER,
            password=DB_PASSWORD,
            host=DB_HOST,
            port=DB_PORT
        )
        cur = conn.cursor()
        cur.execute('''
            CREATE TABLE IF NOT EXISTS players (
                id SERIAL PRIMARY KEY,
                nickname VARCHAR(100) UNIQUE NOT NULL,
                coins INTEGER DEFAULT 0,
                fish_caught INTEGER DEFAULT 0,
                last_fish VARCHAR(100) DEFAULT '',
                inventory_json TEXT DEFAULT '[]',
                furniture_json TEXT DEFAULT '[]',
                updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
            )
        ''')
        conn.commit()
        cur.close()
        conn.close()
        USE_POSTGRES = True
        print("[OK] Подключена база данных PostgreSQL (fishist)")
    except Exception:
        USE_POSTGRES = False
        print("[INFO] PostgreSQL недоступен, включена локальная БД SQLite (fishist_local.db)")
        init_sqlite()

def init_sqlite():
    conn = sqlite3.connect('fishist_local.db')
    c = conn.cursor()
    c.execute('''
        CREATE TABLE IF NOT EXISTS players (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            nickname TEXT UNIQUE NOT NULL,
            coins INTEGER DEFAULT 0,
            fish_caught INTEGER DEFAULT 0,
            last_fish TEXT DEFAULT '',
            inventory_json TEXT DEFAULT '[]',
            furniture_json TEXT DEFAULT '[]',
            updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        )
    ''')
    conn.commit()
    c.close()
    conn.close()

@app.route('/')
def index():
    return send_from_directory('.', 'index.html')

@app.route('/game/<path:path>')
def game_files(path):
    return send_from_directory('game', path)

@app.route('/api/save', methods=['POST'])
def save_progress():
    data = request.get_json(force=True)
    nickname = data.get('nickname', '').strip()
    if not nickname:
        return jsonify({'status': 'error', 'message': 'Ник не указан'}), 400

    coins = int(data.get('coins', 0))
    fish_caught = int(data.get('fish_caught', 0))
    last_fish = data.get('last_fish', '')
    inventory_json = data.get('inventory_json', '[]')
    furniture_json = data.get('furniture_json', '[]')

    if USE_POSTGRES:
        import psycopg2
        conn = psycopg2.connect(dbname=DB_NAME, user=DB_USER, password=DB_PASSWORD, host=DB_HOST, port=DB_PORT)
        c = conn.cursor()
        c.execute('''
            INSERT INTO players (nickname, coins, fish_caught, last_fish, inventory_json, furniture_json, updated_at)
            VALUES (%s, %s, %s, %s, %s, %s, CURRENT_TIMESTAMP)
            ON CONFLICT (nickname) DO UPDATE SET
                coins = EXCLUDED.coins,
                fish_caught = EXCLUDED.fish_caught,
                last_fish = EXCLUDED.last_fish,
                inventory_json = EXCLUDED.inventory_json,
                furniture_json = EXCLUDED.furniture_json,
                updated_at = CURRENT_TIMESTAMP
        ''', (nickname, coins, fish_caught, last_fish, inventory_json, furniture_json))
        conn.commit()
        c.close()
        conn.close()
    else:
        conn = sqlite3.connect('fishist_local.db')
        c = conn.cursor()
        c.execute('''
            INSERT INTO players (nickname, coins, fish_caught, last_fish, inventory_json, furniture_json, updated_at)
            VALUES (?, ?, ?, ?, ?, ?, CURRENT_TIMESTAMP)
            ON CONFLICT(nickname) DO UPDATE SET
                coins = excluded.coins,
                fish_caught = excluded.fish_caught,
                last_fish = excluded.last_fish,
                inventory_json = excluded.inventory_json,
                furniture_json = excluded.furniture_json,
                updated_at = CURRENT_TIMESTAMP
        ''', (nickname, coins, fish_caught, last_fish, inventory_json, furniture_json))
        conn.commit()
        c.close()
        conn.close()

    return jsonify({'status': 'ok'})

@app.route('/api/load', methods=['GET'])
def load_progress():
    nickname = request.args.get('nickname', '').strip()
    if not nickname:
        return jsonify({'status': 'error', 'message': 'Ник не указан'}), 400

    row = None
    if USE_POSTGRES:
        import psycopg2
        from psycopg2.extras import RealDictCursor
        conn = psycopg2.connect(dbname=DB_NAME, user=DB_USER, password=DB_PASSWORD, host=DB_HOST, port=DB_PORT)
        c = conn.cursor(cursor_factory=RealDictCursor)
        c.execute('SELECT nickname, coins, fish_caught, last_fish, inventory_json, furniture_json FROM players WHERE nickname = %s', (nickname,))
        row = c.fetchone()
        c.close()
        conn.close()
    else:
        conn = sqlite3.connect('fishist_local.db')
        conn.row_factory = sqlite3.Row
        c = conn.cursor()
        res = c.execute('SELECT nickname, coins, fish_caught, last_fish, inventory_json, furniture_json FROM players WHERE nickname = ?', (nickname,)).fetchone()
        if res:
            row = dict(res)
        c.close()
        conn.close()

    if not row:
        return jsonify({'status': 'not_found'}), 404
    return jsonify({'status': 'ok', 'data': row})

@app.route('/api/data', methods=['GET'])
def get_data():
    leaders = []
    if USE_POSTGRES:
        import psycopg2
        from psycopg2.extras import RealDictCursor
        conn = psycopg2.connect(dbname=DB_NAME, user=DB_USER, password=DB_PASSWORD, host=DB_HOST, port=DB_PORT)
        c = conn.cursor(cursor_factory=RealDictCursor)
        c.execute('SELECT nickname, coins, fish_caught, last_fish FROM players ORDER BY coins DESC, fish_caught DESC LIMIT 10')
        leaders = c.fetchall()
        c.close()
        conn.close()
    else:
        conn = sqlite3.connect('fishist_local.db')
        conn.row_factory = sqlite3.Row
        c = conn.cursor()
        leaders = [dict(r) for r in c.execute('SELECT nickname, coins, fish_caught, last_fish FROM players ORDER BY coins DESC, fish_caught DESC LIMIT 10').fetchall()]
        c.close()
        conn.close()

    db_type = 'PostgreSQL' if USE_POSTGRES else 'Локальная БД (авторежим)'
    return jsonify({'leaders': leaders, 'db_type': db_type})

if __name__ == '__main__':
    try_init_postgres()
    app.run(host='127.0.0.1', port=5000, debug=False)
