# My Awesome RPG Core

Unity에서 RPG 캐릭터의 능력치, 체력, 장비 규칙을 만들어 보는 개인 개발 프로젝트입니다. 캐릭터 하나를 `Actor`로 표현하고, 필요한 기능을 컴포넌트로 조합합니다. 지금 살펴보기 좋은 예제는 **힘을 올렸을 때 피해 보너스와 최대 체력이 어떻게 달라지는지** 확인하는 스탯 실험입니다.

## 스탯 실험 따라 하기

프로젝트에 기록된 Unity 에디터 버전은 `6000.3.10f1`입니다. 현재 저장소에는 `Packages/manifest.json`이 빠져 있습니다. 새로 클론한 환경에서 패키지 참조 오류가 나면 원본 프로젝트의 패키지 설정을 먼저 복원하세요.

1. Unity에서 `Assets/Scenes/SampleScene.unity`를 엽니다.
2. 빈 GameObject를 만들고 `TestScript`를 붙입니다. Play를 누르면 스크립트가 테스트용 Actor를 생성합니다.
3. **Tools → Actor Stats Tracker**를 열고 **Auto Find Source**를 누릅니다. Game 뷰에 포커스를 둔 뒤 아래 키로 값을 바꿔 보세요.

| 키 | 확인할 수 있는 변화 |
| --- | --- |
| `M` | 힘(`Force`)에 5를 더합니다. 트래커에서 `DamageBonus`와 `MaxHP`를 함께 살펴볼 수 있습니다. |
| `Space` | Actor에게 피해 5를 줍니다. Console에서 남은 체력을 확인할 수 있습니다. |
| `E` / `U` | 테스트 무기를 장착하거나 해제합니다. |
| `D` | Actor에 등록된 컴포넌트 목록을 Console에 출력합니다. |

## 코드 읽는 순서

- **캐릭터 구성** — 테스트용 캐릭터에 어떤 컴포넌트를 붙이는지는 [ActorFactory](Assets/Scripts/Factories/ActorFactory.cs)에서, 등록한 컴포넌트를 타입으로 찾는 방식은 [Actor](Assets/Scripts/Actors/Actor.cs)에서 볼 수 있습니다.
- **능력치 계산** — [StatsComponent](Assets/Scripts/Components/StatsComponent.cs)에서 기본 능력치와 파생 능력치의 관계를 정의합니다. [ModifiableStat](Assets/Scripts/Stats/ModifiableStat.cs)은 보정값을 관리하고, [FormulaSource](Assets/Scripts/Stats/Sources/FormulaSource.cs)는 의존하는 스탯의 변화를 계산에 반영합니다.
- **Unity와의 연결** — [TestScript](Assets/Scripts/Testing/TestScript.cs)는 키 입력을 받아 Actor의 상태를 바꿉니다. [Actor Stats Tracker](Assets/Editor/ActorStatsTrackerWindow.cs)는 Play Mode에서 같은 Actor의 능력치와 체력을 보여 줍니다.

## 개발 방향

RPG 규칙을 입력·화면 표시와 분리해 다른 장면에서도 같은 캐릭터 로직을 재사용하는 것이 목표입니다. Unity 2D 쪽에서는 드래그한 반대 방향으로 캐릭터를 발사하는 [슬링](Assets/Scripts/Components/SlingComponent.cs)과 [넉백](Assets/Scripts/Components/KnockbackComponent.cs)을 실험하고 있습니다. 공격자와 방어자의 스탯으로 최종 피해를 정하는 [전투 계산](Assets/Scripts/Combat/CombatResolver.cs)은 아직 구현 전입니다.
