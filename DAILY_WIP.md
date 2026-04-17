# 데일리 WIP - 빠른 재시작

매일 이 파일 하나만 사용하세요.
원칙: 체크박스 위주, 문장은 짧게.

## 퇴근 전 정리 (60초)
- [ ] 1) 코드 상태 저장 (하나 선택)
  - [ ] 커밋: git add -A ; git commit -m "WIP: <오늘 작업>, next: <내일 첫 작업>"
  - [ ] 스태시: git stash push -m "WIP: <오늘 작업>, next: <내일 첫 작업>"
- [ ] 2) 아래 5줄 작성

오늘 한 일:
- ModifiableStat의 modifier 변경 이벤트 전파를 살리고, formula 기반 DerivedStat이 현재 값으로 다시 계산되도록 수정함.
- StatsComponent의 derived formula가 초기값을 캡처하지 않도록 정리해 Force/Will/Agility 변화가 파생 스탯에 반영되게 맞춤.
- Actor Stats Tracker 에디터 창을 복구해서 Play Mode에서 Actor의 현재 StatsComponent 값을 추적할 수 있게 함.
- Assets 루트와 Assets/Scripts 루트에 흩어져 있던 cs 파일들을 역할별 폴더로 정리하고 meta 파일까지 함께 이동함.

현재 상태:
- StatsComponent, ModifiableStat, FormulaSource의 갱신 흐름은 연결되어 있고, 루트 스크립트 정리도 끝남.
- Assets/Scripts 루트 아래에 분류되지 않은 cs 파일은 없음.

막힌 점/리스크:
- Feat/Background/Skill의 최종 책임 분리는 아직 설계 진행 중이라, 이후 기능 추가 시 컴포넌트 경계가 다시 흔들릴 수 있음.

내일 첫 작업 (딱 1개):
- Feat, Background, Skill의 책임 경계를 확정하고 각 컴포넌트/데이터 에셋의 역할을 한 줄 규칙으로 정리하기.

완료 기준 (체크 가능한 조건):
- PrimaryStat 수정 시 DerivedStat Value가 실제로 즉시 바뀌고, Actor Stats Tracker에서 같은 값이 보이면 완료.
- Assets 루트와 Assets/Scripts 루트에 분류되지 않은 cs 파일이 0개이면 완료.
- 오늘 수정한 stats/tracker 관련 파일이 컴파일 에러 없이 유지되면 완료.

## 아침 재시작 (60초)
- [ ] 1) 어제 맥락 복구 (하나 선택)
  - [ ] 커밋한 경우: git log -1 --oneline
  - [ ] 스태시한 경우: git stash list
- [ ] 2) 먼저 "내일 첫 작업" 한 줄만 읽기
- [ ] 3) 바로 시작하고 결과 한 줄만 업데이트

첫 25분 후 결과:
- 

## 한 줄 규칙
- 한 항목당 문장 하나만 작성.
- "내일 첫 작업"은 바로 실행 가능한 행동 하나로 작성.