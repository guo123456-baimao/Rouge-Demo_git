•	Bullet/    子弹模块核心目录，涵盖子弹数据、碰撞伤害与回收逻辑，支持多等级子弹预制体与对象池预热。关键脚本：BulletController.cs（碰撞、伤害、回收）、BulletDate.cs（子弹 SO 数据）。

•	CustomDate/   自定义数据/包装器目录（项目内部小类型），	核心职责：放置用于项目内部管理的轻量自定义类型/包装器（非游戏数据 SO），用于 Addressables 资源管理的引用计数封装。

•	Enemys/   敌人模块核心目录，涵盖敌人属性配置（SO）、有限状态机（FSM）实现、寻路/检测/攻击/死亡等行为脚本与视图。关键脚本：Enemy_Model.cs、Enemy_State.cs、Enemy_StateMachine.cs、Enemy_Controller.cs、Enemy_View.cs（Animator）。该模块使用 NavMesh进行寻路与范围检测。

•	Factorys/   工厂模块核心目录，涵盖基类工厂与具体工厂实现，负责敌人/对象的按区域生成与对象池预热。关键脚本示例：EnemyFactory（抽象生成逻辑）、SkeletonFactory.cs（骨骼敌人工厂），职责：预热 prefab 到池、在指定 spawn 区域生成、处理碰撞/重试逻辑。

•	InputAction/   输入映射，作用：存放 Unity Input System 的 .inputactions 资产。

•	Managers/   全局服务与系统目录，负责资源加载、对象池、音频管理、UI等通用服务。关键脚本：ResManager.cs（Addressables 异步加载 + 缓存/引用计数）、PoolManager.cs（对象池：预热/获取/回收/清空）、AudioManager.cs（BGM/FX 控制）、GameManager.cs（UI 切换 / 暂停 / 摄像机冲击）。

•	Player/   玩家模块核心目录，涵盖玩家输入、移动、瞄准与射击逻辑，血量与死亡处理，动画表现（MVC 分层）。关键脚本：PlayerController.cs（输入/射击/换弹/血量逻辑）、PlayerModel.cs（Player 数据 SO）、PlayerView.cs（Animator 控制）、PlayerHpText.cs（血量 UI）。

•	PropData/   道具数据目录（ScriptableObject），定义可拾取/使用的道具属性（如移速、子弹速度、弹匣容量、血量），供道具/关卡系统使用。关键脚本：PropDate.cs(道具数据 SO)、DateModify(道具启用时逻辑)。

•	Skill/   技能模块核心目录，涵盖技能基类与具体技能实现，负责技能激活、冷却、效果和与 PropManager 的交互。关键脚本示例：Skill.cs（基类），DashSkill、ThunderSkill、SwordSkill（具体实现），职责：技能状态管理、效果生成（池化）、与 UI/道具系统联动。

•	Tool/   通用工具与 UI 辅助目录，放置复用小组件与开发/展示辅助脚本。关键脚本示例：Damage_Text.cs（伤害飘字）、WeaponText.cs（弹药显示）、CheckTool.cs（Gizmos 半径）、SwitchScene.cs（场景切换）。职责：UI 更新、调试/可视化工具、通用小组件。
