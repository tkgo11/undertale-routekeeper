<p align="center">
  <img src="docs/images/routekeeper-banner.svg" alt="ROUTEKEEPER" width="760">
</p>

<h3 align="center">UNDERTALE 비공식 루트 가이드 모드</h3>

<p align="center">
  <a href="https://github.com/tkgo11/undertale-routekeeper/releases"><img alt="공개 베타 다운로드" src="https://img.shields.io/badge/Download-Public%20beta-ffd34d?style=for-the-badge"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="docs/beta-tester.md">사용자 안내</a> · <a href="https://github.com/tkgo11/undertale-routekeeper/issues">버그 제보</a></p>

ROUTEKEEPER는 UNDERTALE에 루트별 목표, 진행 상황, 선택 관련 안내를 추가합니다.
플레이어가 직접 게임을 조작하며 원하는 루트를 진행할 수 있도록 돕습니다.
Windows 베타 런처는 별도의 게임 복사본을 준비하고 로컬 세이브 복구 절차를 제공합니다.

> [!IMPORTANT]
> 실험적 베타입니다. 개발자는 직접 테스트에서 정상 동작을 보고했으나 정확한 빌드와
> 테스트 범위는 문서화되지 않았습니다. 모든 엔딩이나 Steam 계정 기록의 복구가 보장되지는 않습니다.

## 주요 기능

- 5개 엔딩 계열과 18개 세부 중립 엔딩 및 Any 목표
- 진정한 불살 엔딩 Stay/Leave 분기와 목표·진행 표시
- Off / Passive / Active / Forced(실험적) 모드
- 픽셀 스타일 HUD, 한국어 및 영어 메뉴
- 별도 복사본 준비, 명시적 실행 동의, 로컬 복구 보호
- 로컬 테스트 체크리스트, 검토된 스크린샷 및 오프라인 보고서

## 다운로드 및 실행

Windows 10/11 x64와 정품 UNDERTALE이 필요합니다.
완전한 배포 패키지에는 필요한 런타임과 도구가 포함되어 있습니다.

1. [Releases](https://github.com/tkgo11/undertale-routekeeper/releases)에서 공개 베타를 찾습니다.
   공개 버전이 없으면 아직 다운로드할 수 없습니다.
2. `routekeeper-beta-win-x64.zip`을 내려받고 `SHA256SUMS.txt`로 무결성을 확인합니다.
3. 전체 압축을 일반 로컬 폴더에 풀고 `RouteKeeper.Beta.Windows.exe`를 실행합니다.
4. 언어를 선택하고 [한국어 사용자 안내](docs/beta-tester.md)를 읽은 후 세션을 생성합니다.
5. 필수 조건을 확인하고 별도 복사본을 준비한 뒤 안내되는 동의 및 실행 절차를 따릅니다.

## 주의 사항

현재 프로필은 InspectedOnly이며 일반 설치와 기존 Run 경로는 차단되어 있습니다.
미확인 빌드나 변경된 원본은 거부될 수 있습니다. Steam Cloud를 끄고
사용자 안내의 오프라인 준비 절차를 준수하세요. 로컬 세이브 복구가 Steam 계정 기록까지
복원하는 것은 아닙니다. 복구가 차단되면 백업과 작업 폴더를 보존하세요.

원본 게임, 패치된 게임 데이터, 개인 세이브는 공개 패키지에 포함되지 않습니다.

## 문서 및 기여

[호환성](docs/compatibility.md) · [Steam 안전성](docs/steam-safety.md) ·
[개인정보](docs/private-data.md) · [개발 문서](DEVELOPMENT.md) · [기여 안내](CONTRIBUTING.md)

UNDERTALE은 Toby Fox의 작품입니다. 이 프로젝트는 공식 제휴가 없는 팬 모드입니다.
사용 도구 및 제3자 라이선스는 [영문 안내](README.md#credits-and-notices)를 참고하세요.
