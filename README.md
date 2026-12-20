# Fruit-Game

<!-- 1〜2文で作品を紹介 -->
上から落とした同じフルーツ同士がぶつかると合体して、ひとつ大きなフルーツになる 2D 物理パズルゲームです。合体を重ねて大きなフルーツを作り、ハイスコアを狙います。

<img src="Images/suika-title.png" width="700">

---

## 目次

- [概要](#概要)
- [開発情報](#開発情報)
- [プレイ方法](#プレイ方法)
- [使用技術](#使用技術)
- [実装内容](#実装内容)
- [こだわり・工夫](#こだわり工夫)
- [ディレクトリ構成](#ディレクトリ構成)
- [スクリーンショット](#スクリーンショット)
- [使用アセット](#使用アセット)

---

## 概要

### どんなゲームか

| 項目 | 詳細 |
|------|------|
| ジャンル | 2D 物理落ち物パズル |
| プラットフォーム | PC（Windows） |

<!-- ゲームの流れを箇条書きで -->
1. タイトル画面の「ゲームを始める」でゲーム開始
2. 雲を左右に動かし、雲が持っているフルーツを好きな位置で落とす
3. 同じ種類のフルーツ同士がぶつかると合体し、1 段階大きいフルーツになる（全 11 種類：さくらんぼ → いちご → ぶどう → かき → オレンジ → りんご → なし → もも → パイナップル → メロン → スイカ）
4. 合体するたびにスコアが加算される。「つぎのフルーツ」は画面で確認できる
5. 落としたフルーツが容器上部のボーダーラインに触れるとゲームオーバー。結果画面から「もう一度」か「タイトルへ戻る」を選ぶ

### 制作の目的

> Unity の学習とポートフォリオ作成が目的です。とにかく経験を積むため、簡単なものでも数をこなすことを重視して制作しました。

---

## 開発情報

| 項目 | 詳細 |
|------|------|
| 開発期間 | 2 日間（2026/12/14 〜 2026/12/15） |
| 開発人数 | 1 人 |
| 担当 | 企画・プログラム・UI・素材準備（すべて） |

---

## プレイ方法

### ブラウザでプレイ

unityroomで公開しています：[こちらからプレイ](https://unityroom.com/games/fruit-game)

### プレイ動画

> [![ローカル対戦のデモ動画](https://img.youtube.com/vi/iXoJvJIrZ8s/0.jpg)](https://www.youtube.com/watch?v=iXoJvJIrZ8s)


### 動作環境

- Unity 6000.4.10f1 以降
- UniTask（Package Manager が Git URL から自動で取得します。初回はインターネット接続が必要です）

### Unity エディタで起動する手順

```bash
# 1. リポジトリのクローン
git clone https://github.com/nasu-cell/Fruit-Game.git

# 2. Unity Hub でプロジェクトを開く
#    [Open] → クローンしたフォルダを選択

# 3. 最初のシーンを開く
#    Assets/Scenes/TitleScene.unity

# 4. Play ボタンでゲーム開始
```

### 操作方法

| 操作 | キー |
|------|------|
| 雲（フルーツ）を左右に移動 | `A` / `D`、ゲームパッド左スティック |
| フルーツを落とす | `マウス左クリック`、ゲームパッド東ボタン（Xbox: B / PS: ○） |
| 画面のボタン操作 | `マウス左クリック` |

---

## 使用技術

| カテゴリ | 技術 |
|----------|------|
| **ゲームエンジン** | Unity 6000.4.10f1 |
| **言語** | C# |
| **グラフィクス** | URP（2D Renderer） |
| **物理** | Physics 2D（Rigidbody2D / Collider2D / PhysicsMaterial2D） |
| **非同期処理** | UniTask |
| **UI** | uGUI / TextMesh Pro |
| **入力** | Input System（`.inputactions` から C# クラスを自動生成） |
| **バージョン管理** | Git / GitHub |
| **開発環境** | Windows 11 / Visual Studio |

---

## 実装内容

### 全体構成

<!-- 主要スクリプト同士の関係を図で -->
```
PlayerInput        入力の読み取り。Move 値の公開と OnDrop イベントの発行
  │ OnDrop
  ├─▶ CloudController   雲の移動（左右の範囲を制限）と、持っているフルーツの投下
  │     │ OnFruitDropped
  │     ▼
  │   GameManager       ゲーム進行（開始・次のフルーツ生成・スコア・ゲームオーバー・リスタート）
  │     ├─ FruitSpawner     フルーツ Prefab の生成と初期化
  │     │    └─ FruitBehavior  フルーツ個体。雲への追従・投下・同種との合体
  │     ├─ UIManager        スコア／つぎのフルーツ／結果パネルの表示
  │     └─ AudioManager     BGM と SE の再生
  └─▶ AudioManager       投下 SE

Border             ボーダーライン。投下済みフルーツが触れたら GameManager.GameOver()
SceneMover         タイトル → ゲームシーンへの遷移
```

### 1. フルーツの合体

各フルーツ Prefab は `sizeNumber`（0〜10）を持ち、`FruitSpawner` の Prefab リストと番号を合わせています。`OnCollisionEnter2D` で相手が同じ `sizeNumber` なら、2 つを消して中間地点に `sizeNumber + 1` のフルーツを生成します。生成したフルーツは雲を経由せず、すぐに物理演算を有効にします。

衝突イベントは**両方のフルーツで**発生するため、`isMerging` フラグで二重合体を防いでいます。

```csharp
FruitBehavior opponent = collision.gameObject.GetComponent<FruitBehavior>();
if (opponent == null || opponent.isMerging) return;
if (opponent.SizeNumber != sizeNumber) return;

isMerging = true;
opponent.isMerging = true;   // 相手側の OnCollisionEnter2D で再度合体しないようにする

Vector3 spawnPoint = (transform.position + collision.gameObject.transform.position) / 2;
int newSizeNumber = sizeNumber + 1;
Destroy(gameObject);
Destroy(opponent.gameObject);

if (newSizeNumber <= Spawner.MaxSizeNumber)
    Spawner.SpawnFruit(spawnPoint, newSizeNumber, true);   // 合体後のフルーツは即落下
GameManager.ScoreUpdate(scorePoints[newSizeNumber]);
```

スイカ同士が合体した場合は新しいフルーツは生成されず、スコアだけが加算されて 2 つとも消えます。

### 2. スコア

合体後のフルーツの段階に応じて、`scorePoints` テーブルからスコアを加算します。値は三角数（1, 3, 6, 10, 15, 21, 28, 36, 45, 55, 66）になっていて、大きいフルーツを作るほど得点が伸びます。

### 3. フルーツの投下と次の生成

生成直後のフルーツは `Rigidbody2D.simulated = false` にして、毎フレーム雲の位置（＋オフセット）に追従させます。投下入力で `simulated = true` にすると物理演算が始まります。

投下後は `UniTask.Delay` で一定時間（0.3 秒）待ってから次のフルーツを生成します。最初と次のフルーツは小さい 5 種類（さくらんぼ〜オレンジ）からランダムに選び、次に出るフルーツを UI に表示します。

```csharp
private async UniTask SpawnDelay(CancellationToken token)
{
    bool canceled = await UniTask.Delay(TimeSpan.FromSeconds(delayTime), cancellationToken: token)
                                 .SuppressCancellationThrow();
    if (canceled || !isPlaying) return;
    SpawnNext(nextSizeNumber);
}
```

### 4. ゲームオーバーとリスタート

容器上部の `Border`（Trigger）に**投下済み**のフルーツ（`IsDropping == true`）が触れるとゲームオーバーになります。雲が持っているだけのフルーツは判定しません。

ゲームオーバー時は BGM を止め、生成待ちのタスクをキャンセルし、`OnGameOver` イベントで雲が持っているフルーツを破棄します。リスタート時は `OnRestart` イベントを受けて、各フルーツが自分自身を破棄し、UI はスコアと結果パネルをリセットします。

### 5. 入力

Input System の `GameInput.inputactions` から C# クラスを生成し、`PlayerInput` で読み取ります。移動は 1D Axis（`A`/`D`）と左スティック、投下はマウス左クリックとゲームパッド東ボタンに割り当てています。プレイ中（`GameManager.IsPlaying`）だけ入力を受け付けます。

---

## こだわり・工夫

### イベントでスクリプト同士の依存を減らす

- **課題:** 入力、雲、ゲーム進行、サウンドが互いのメソッドを直接呼び合うと、依存関係が複雑になる。
- **解決:** `PlayerInput.OnDrop`、`CloudController.OnFruitDropped`、`GameManager.OnGameOver` / `OnRestart` などの C# イベント（`Action`）を用意し、受け取る側が `OnEnable` / `OnDisable` で購読・解除するようにした。
- **設計意図:** 「フルーツを落とした」という 1 つの入力に、雲の投下、SE 再生、次のフルーツ生成がそれぞれ反応できる。発行する側は受け取る側を知らなくて済むため、機能を追加しても既存のスクリプトをほとんど変えなくてよい。

### 合体処理の二重実行を防ぐ

- **課題:** 2 つのフルーツが衝突すると両方の `OnCollisionEnter2D` が呼ばれ、同じペアから合体後のフルーツが 2 個生成されてしまう。
- **解決:** 先に処理した側が、自分と相手の両方に `isMerging = true` を立てる。相手側の処理はこのフラグを見て何もせずに終わる。
- **設計意図:** `Destroy` はフレームの終わりまで実行されないため、オブジェクトの存在だけでは判定できない。そこで状態フラグで明示的に管理した。

### UniTask とキャンセルで次のフルーツ生成を管理する

- **課題:** 投下から次の生成までの待ち時間の途中でゲームオーバーやリスタートが起きると、不要なフルーツが生成されてしまう。
- **解決:** 待機は `UniTask.Delay` で行い、`CancellationTokenSource` を `destroyCancellationToken` とリンクさせた。ゲームオーバー時と再スタート時にキャンセル（作り直し）し、`SuppressCancellationThrow` で例外を出さずに処理を抜けるようにした。
- **設計意図:** コルーチンより待機処理を `async/await` で直線的に書け、シーン破棄時のキャンセルも自動で行える。

### フルーツの種類をデータで増やせるようにする

- **課題:** フルーツごとに処理を書くと、種類の追加や並べ替えが大変になる。
- **解決:** 全フルーツで共通の `FruitBehavior` を使い、違いは Prefab の `sizeNumber`・見た目・コライダーだけにした。最大段階は `FruitSpawner` の Prefab リストの長さ（`MaxSizeNumber => Fruits.Count - 1`）から求める。
- **設計意図:** Prefab をリストに追加するだけで段階を増やせ、コードを変更せずに調整できる。

### 今後の課題

- [ ] ゲーム開始前の演出を作る（`UIManager.GameStartDisplay` は現在 2 秒待つだけ）
- [ ] ハイスコアを保存する（PlayerPrefs など）
- [ ] `Border` でフルーツ以外のオブジェクトが触れたときの null チェックを追加する
- [ ] `UIManager` のイベント購読を `OnDisable` で解除する
- [ ] 使っていないシーン（`SampleScene`）や入力アセット（`InputSystem_Actions`）を整理する
- [ ] 合体時のエフェクトを追加する

---

## ディレクトリ構成

```
Assets/
├── Art/                  # フルーツ・背景・雲・容器のスプライト
├── Audio/                # ゲームで使う BGM / SE
│   ├── BGM/
│   └── SE/               # DropSE（投下）/ MergeSE（合体）
├── Font/                 # UI 用フォントと TextMesh Pro の SDF アセット
├── Physics Material/     # フルーツ用 PhysicsMaterial2D（摩擦 0.4 / 反発 0）
├── Prefabs/              # フルーツ 11 種と背景・容器
├── Scenes/
│   ├── TitleScene.unity  # タイトル画面
│   └── GameScene.unity   # ゲーム本編
├── Scripts/
│   ├── GameManager.cs      # ゲーム進行・スコア・ゲームオーバー・リスタート
│   ├── FruitSpawner.cs     # フルーツの生成
│   ├── FruitBehavior.cs    # フルーツの追従・投下・合体
│   ├── CloudController.cs  # 雲の移動とフルーツの投下
│   ├── PlayerInput.cs      # 入力の読み取りとイベントの発行
│   ├── Border.cs           # ゲームオーバーの判定ライン
│   ├── UIManager.cs        # スコア・つぎのフルーツ・結果パネルの表示
│   ├── AudioManager.cs     # BGM / SE の再生
│   ├── SceneMover.cs       # シーン遷移
│   └── GameInput.cs        # Input System の自動生成クラス
└── GameInput.inputactions  # 入力アクションの定義
```

外部アセットは [使用アセット](#使用アセット) を参照してください。

---

## 使用アセット

| 素材名 | 提供元 | 用途 | ライセンス |
|--------|--------|------|------------|
| フルーツ・背景・雲・容器の画像 | AI 画像生成 | スプライト |　なし　|
| Casual & Relaxing Game Music | Unity Asset Store（無料アセット） | BGM | Standard Unity Asset Store EULA |
| Casual Game Sounds U6 | Unity Asset Store（無料アセット） | SE | Standard Unity Asset Store EULA |
| UniTask | Cysharp | 非同期処理 | MIT License |

本プロジェクトに含まれるサードパーティアセットは、各提供元のライセンスに従います。
