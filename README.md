<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** DrakiaXYZ
- **Original Repository:** SPT-LootRadius
- **Original Link:** https://github.com/DrakiaXYZ/SPT-LootRadius
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# LootRadius

레이드 중 인벤토리를 열면 **주변 바닥의 아이템이 오른쪽 패널에 모여서** 뜹니다. 하나씩 주우려고 바닥을 쳐다볼 필요가 없습니다.

현재 기준 **SPT 5.0**. 클라이언트 전용입니다(서버 모드 없음).

SPT 4.1을 쓰시면 [이전 판(4.1)](https://github.com/danyhappy564-cmyk/SPT-LootRadius-zzap--Bootleg-/releases/tag/4.1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/SPT-LootRadius-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

> **원작자 · 원본**
> **DrakiaXYZ** — https://github.com/DrakiaXYZ/SPT-LootRadius
>
> 이 저장소는 위 원작의 **포크**입니다. 기능은 원작과 같습니다.

## 쓰는 법

레이드 중 인벤토리(`Tab`)를 열면 오른쪽에 **Nearby Items** 패널이 생깁니다.

- 반경 안에 있고 시야가 막히지 않은 아이템이 담깁니다. 발밑 0.35m 안쪽은 시야가 막혀 있어도 담깁니다(바닥에 살짝 파묻힌 아이템용).
- Ctrl+클릭이나 드래그로 가져옵니다.
- 내 물건을 이 패널에 넣고 인벤토리를 닫으면 바닥에 버립니다.
- 가져가지 않은 아이템은 원래 자리에 그대로 있습니다.
- 퀘스트 아이템은 이 패널에서 드래그가 막혀 있습니다.

## 설정 (F12)

| 항목 | 기본값 | 범위 |
|---|---|---|
| `1. General` → `Loot Radius` | 2m | 0~10m |

## 설치

릴리즈의 `DrakiaXYZ-LootRadius-2.0.0.zip`을 SPT 폴더에 풀어 주세요.

| 파일 | 위치 |
|---|---|
| `DrakiaXYZ-LootRadius.dll` | `BepInEx/plugins/` |

## 빌드

```
dotnet build SPT-LootRadius.csproj -c Release
```

`release/DrakiaXYZ-LootRadius-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

원작 DrakiaXYZ. `LICENSE.txt` 참고.
