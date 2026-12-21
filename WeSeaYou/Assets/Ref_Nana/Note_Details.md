# NanamuneCreate0の個別仕様メモ

[Note.md](Note.md) と同じく、NanamuneCreate0 本人のチャットでのみ適用・更新する。

## ActionScene の現行ステージ

SceneInitializer_ActionScene で採用した以下の 3 ステージを、今後の作業では現行ステージとして扱う。

- `Area1_20261220`
- `Area2_20261220`
- `Area3_20261220`

## スキルの操作

- 合成には「簡単操作」と「上級操作」がある。
- 角パワーにも「簡単操作」と「上級操作」がある。

## Area1_202612 の案内用TV

順繰りがOFF（`PublicStaticStatus.SkillRoutine_Config == false`）のとき、左から **ジャンプ → 角パワー → 角パワー中の移動 → 合成 → チャレンジ** の順。

1台目は `KeyConfigReflector_TV` で `PublicStaticStatus.SwapABXY` に合わせる。ON は ×、OFF は ○。

左から2番目のTV（角パワー案内）は同じスクリプトで4通りのプレハブを切り替える。前半1.2秒は `SwapABXY` がONなら△、OFFなら□。後半1.8秒は `EasyUtyuSkill_Config` がONなら簡単、OFFなら上級。各プレハブの専用Animator Controllerで前半と後半を順にループする。

3台目も同じスクリプトで `PublicStaticStatus.EasyUtyuSkill_Config` に合わせる。簡単操作（ON）は `PowerJunp_Down`、上級操作（OFF）は `PowerJunp_R`。4・5台目の切り替えは指示を待つ。

## 宝箱の画像と Scale

宝箱は元の Area1・Area2・Area3 を基準にする。後発の Area1_202612・Area2_202612 などでは、対応する元エリアの画像と Scale に合わせる。宝箱本体と Sprite の Scale はいずれも (1, 1, 1)。画像は Area1 が takarabako_1、Area2 が takarabako_3、Area3 が takarabako_5（32 × 32、PPU 32）。
