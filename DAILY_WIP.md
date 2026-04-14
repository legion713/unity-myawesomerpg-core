# 데일리 WIP - 빠른 재시작

매일 이 파일 하나만 사용하세요.
원칙: 체크박스 위주, 문장은 짧게.

## 퇴근 전 정리 (60초)
- [ ] 1) 코드 상태 저장 (하나 선택)
  - [ ] 커밋: git add -A ; git commit -m "WIP: <오늘 작업>, next: <내일 첫 작업>"
  - [ ] 스태시: git stash push -m "WIP: <오늘 작업>, next: <내일 첫 작업>"
- [ ] 2) 아래 5줄 작성

오늘 한 일:
- ModifiableStat을 IStatSource 기반으로 정리해 fixed 베이스와 formula 베이스를 같은 구조에서 처리하도록 리팩토링함.

현재 상태:
- ModifiableStat, FixedSource, FormulaSource의 연결 구조는 정리했지만 StatsComponent는 아직 새 스탯 구조에 맞게 최신화하지 못함.

막힌 점/리스크:
- formula 의존 스탯 변경 전파 방식과 StatsComponent 연동 경계가 아직 확정되지 않아 통합 시 값 갱신 누락 위험이 있음.

내일 첫 작업 (딱 1개):
- StatsComponent를 ModifiableStat + IStatSource 구조로 이관하고 Force/Will 기반 파생 스탯 2개를 실제 참조 방식으로 동작 확인하기.

완료 기준 (체크 가능한 조건):
- StatsComponent에서 최소 2개 PrimaryStat과 2개 DerivedStat이 formula 기반으로 연결되고, PrimaryStat 변경 시 DerivedStat 재계산 로그가 즉시 확인되면 완료.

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