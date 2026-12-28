using static Scripts.Structure.WeaponDefinition;
using static Scripts.Structure.WeaponDefinition.AmmoDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.AreaOfDamageDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.AreaOfDamageDef.AoeShape;
using static Scripts.Structure.WeaponDefinition.AmmoDef.AreaOfDamageDef.Falloff;
using static Scripts.Structure.WeaponDefinition.AmmoDef.DamageScaleDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.DamageScaleDef.CustomScalesDef.SkipMode;
using static Scripts.Structure.WeaponDefinition.AmmoDef.DamageScaleDef.DamageTypes.Damage;
using static Scripts.Structure.WeaponDefinition.AmmoDef.DamageScaleDef.DeformDef.DeformTypes;
using static Scripts.Structure.WeaponDefinition.AmmoDef.DamageScaleDef.ShieldDef.ShieldType;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EjectionDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EjectionDef.SpawnType;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.EwarMode;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.EwarType;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.PushPullDef.Force;
using static Scripts.Structure.WeaponDefinition.AmmoDef.FragmentDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.FragmentDef.TimedSpawnDef.PointTypes;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.AdvBillboardsDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.DecalDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.LineDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.LineDef.FactionColor;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.LineDef.Texture;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.LineDef.TracerBaseDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.PatternDef.PatternModes;
using static Scripts.Structure.WeaponDefinition.AmmoDef.ShapeDef.Shapes;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.ConditionOperators;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.Conditions;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.FwdRelativeTo;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.ReInitCondition;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.RelativeTo;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.StageEvents;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.UpRelativeTo;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.ApproachDef.ModelRelativeTo;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.GuidanceType;
using static VRageRender.MyBillboard.BlendTypeEnum; // 41 lines of usings... lmao

namespace Scripts
{ // Don't edit above this line
    partial class Parts
    {
        private AmmoDef AmmoType1 => new AmmoDef // Your ID, for slotting into the Weapon CS
        {
            AmmoMagazine = "Energy", // SubtypeId of physical ammo magazine. Use "Energy" for weapons without physical ammo.
            AmmoRound = "Ammo 1", // Unique name used in server overrides and in the terminal (default).  Should be different for each ammoDef used by the same weapon.  Referred to for Shrapnel.
            TerminalName = "", // Optional terminal name for this ammo type, used when picking ammo/cycling consumables.  Safe to have duplicates across different ammo defs.
            HybridRound = false, // Use both a physical ammo magazine and energy per shot.
            EnergyCost = 0.1f, // Scaler for energy per shot (EnergyCost * BaseDamage * (RateOfFire / 3600) * BarrelsPerShot * TrajectilesPerBarrel). Uses EffectStrength instead of BaseDamage if EWAR.  If patterning ammos, only the main ammo (first fired) will count toward energy.
            BaseDamage = 111f, // Direct damage; one steel plate is worth 100.
            BaseDamageCutoff = 50,  // Maximum amount of pen damage to apply per block hit.
                                    // Optional penetration mechanic to apply damage to blocks beyond the first hit, without requiring the block to be destroyed.  
                                    // Overwrites normal damage behavior of requiring a block to be destroyed before damage can continue.  0 disables. 
                                    // To limit max # of blocks hit, set MaxObjectsHit to desired # and ensure CountBlocks = true in ObjectsHit, otherwise it will continue until BaseDamage depletes
            /* BaseDamageCutoff will subtract itself * any cutoff multipliers (see DamageScales.ArmorForCutoff for example) until BaseDamage is depleted. The actual damage it will do is affected by the other damage modifiers.
            * Ie. If BaseDamage is 2000, BaseDamageCutoff is 100, it hits light armor and DamageScales.ArmorForCutoff.Light = 2f, and DamageScales.Armor.Light = 0.1f:
            * Each light armor block can subtract up to 100 * 2 (200) damage from BaseDamage, but will only do 200 * 0.1f (20) damage to each block.
            * Therefore it will go through 10 blocks of light armor before stopping and deal 20 damage to each. Against other blocks it will go through 20 of them, dealing 100 damage to each.*/
            Mass = 0f, // In kilograms; how much force the impact will apply to the target, multiplied by projectile speed at time of impact (beams only use the Mass value specified, no multiplier)
            Health = 0, // How much damage the projectile can take from other projectiles (base of 1 per hit) before dying; 0 disables this and makes the projectile untargetable.
            BackKickForce = 0f, // Recoil. This is applied to the Parent Grid.
            DecayPerShot = 0f, // Damage to the firing weapon itself. 
			       //float.MaxValue will drop the weapon to the first build state and destroy all components used for construction
			       //If greater than cube integrity it will remove the cube upon firing, without causing deformation (makes it look like the whole "block" flew away)
            HardPointUsable = true, // Whether this is a primary ammo type fired directly by the turret. Set to false if this is a shrapnel ammoType and you don't want the turret to be able to select it directly.
            EnergyMagazineSize = 1, // For energy weapons, how many shots to fire before reloading.
            IgnoreWater = false, // Whether the projectile should be able to penetrate water when using WaterMod.
            IgnoreVoxels = false, // Whether the projectile should be able to penetrate voxels.
            IgnoreGrids = false, // Disables collisions with grid and defense shields. Designed for fragments designed to time things (where a grid could disrupt) or for anti projectile weapons being able to fire through grids.
            HeatModifier = -1f, // Allows this ammo to modify the amount of heat the weapon produces per shot.
            AllowNegativeHeatModifier = false, // Bypasses ammo.AmmoDef.HeatModifier > 0 check to allow ammo types to reduce heat on weapons. Done this way to preserve backwards compatibility.
                                               // Useful for having ammo types that take away rather than give heat.
            HeatNeededToFire = 0, // Makes an ammo require heat in order to be able to be fired.
                                  // It should be noted that this does NOT subtract the heat, use AmmoDef.AllowNegativeHeatModifier to subtract the desired amount.
            NpcSafe = false, // This is you tell npc moders that your ammo was designed with them in mind, if they tell you otherwise set this to false.
            GridsTargetSeekersTargetingThis = false, // If true, any Smart projectiles targeting this projectile will be added to grid threat lookups (and therefore will be shot at)
            NoGridOrArmorScaling = true, // If you enable this you can remove the damagescale section entirely.
            UnderwaterOnly = false, // Ammo is killed when outside of water when using WaterMod
            Sync = new SynchronizeDef
            {
                Full = false, // Use only on PD-killable (guided) projectiles that need to be replicated precisely on the client. It increases network traffic. When the projectile is fired (according to local game states), the clients don't locally spawn it, and instead, the server sends spawn packets to all clients, which spawns it exactly where the server spawned it. This also attaches a network identity to the projectile, allowing further replication, which you can control below.
                PointDefense = false, // Only if Full is enabled. Server will inform clients of what projectiles have died by PD defense and will trigger destruction.
                OnHitDeath = false, // Only if Full enabled. Server will inform clients when projectiles die due to them hitting something and will trigger destruction.
                SyncApproachChanges = false, // Only if Full is enabled. Server will inform clients when projectile approach stages are modified along with their stages. Enable this if the stages do important things, and whose stage changes aren't deterministic (ex. only time alive determines stage)
                PositionSyncInterval = 0, // Only if Full is enabled. The interval for sending the position and velocity of Full torpedoes. Use carefully, since this adds constant network traffic while the torpedo is in flight. Set to 0 to disable.
                UseAltPositionPatch = false, // Alternate method to resolve position errors which keeps velocity continuous (no sudden jumps). Only use if theres jittering issues due to the velocity discontinuities
                AltPatchTimeConstant = 2, // Determines how fast clients reduce the position error with the alternate method. Higher values have the error go down much faster, but is more jittery
                PositionPatchWindow = 0, // Only if Full is enabled. When a client receives a position update and the difference is large, the client will try to reconcile the torpedo over this window. This must be lower than the position sync interval. Set to 0 to disable.
                PositionUpdateOnRandomize = false, // Only if Full is enabled. When new random offsets are calculated by homing projectiles, sends an update with them, which will reduce overall deltas. The periodic position update itself also contains those deltas, so only use this if your projectile refreshes random positions quite often.
                // The following are optional values that can be enabled to be sent during position patches. These NEED PositionPatchWindow greater than 0, on top of Full being enabled.
                SyncRandomState = false, // Send random state. If your projectile has anything that has some randomization (ie. fragments, approach randomization, approach orbits, offsets (although these are synced), etc), then enable this.
                SyncHealth = false, // send remaining projectile health. Usually not needed unless approaches use it to modify behavior
                SyncDistanceTraveled = false, // send distance traveled. Usually not needed unless approaches use it to modify behavior
                SyncRelativeAge = false, // send how long the projectile has been alive. Only needed if something that uses age is desyncing in your case.
                SyncFrags = false, // send how many fragments have been generated and when the last one was. Usually not needed unless approaches use it, or if the projectile has TimedSpawns on a long interval and it can be observed that they do actually desync.
                SyncTotalAcceleration = false, // Send how much delta V the projectile has left in position patch packets. Not usually needed unless projectiles with total acceleration are observed to desync majorly without it
            },
            Shape = new ShapeDef // Defines the collision shape of the projectile, defaults to LineShape and uses the visual Line Length if set to 0.
            {
                Shape = LineShape, // LineShape or SphereShape. LineShape is deprecated. It boils down to a sphere, which has a diameter calculated from the speed of the torpedo, to be close to the old behavior (for backwards compatibility).
                Diameter = 1, // For SphereShape this is diameter. LineShape ignores this.
            },
            ObjectsHit = new ObjectsHitDef
            {
                MaxObjectsHit = 0, // Limits the number of grids or projectiles that damage can be applied to, useful to limit overpenetration; 0 = unlimited.
                CountBlocks = false, // Counts individual blocks, not just entities hit.  Note that every block touched by primary damage hits will count toward MaxObjectsHit
                SkipBlocksForAOE = false, //If CountBlocks = true this will determine if AOE hits are counted against MaxObjectsHit.  Set true to skip counting for AOE
            },
            Fragment = new FragmentDef // Formerly known as Shrapnel. Spawns specified ammo fragments on projectile death (via hit or detonation).
            {
                AmmoRound = "MagicFragment", // AmmoRound field of the ammo to spawn.
                Fragments = 100, // Number of projectiles to spawn.
                Degrees = 15, // Cone in which to randomize direction of spawned projectiles.
                Reverse = false, // Spawn projectiles backward instead of forward.
                DropVelocity = false, // fragments will not inherit velocity from parent.
                Offset = 0f, // Offsets the fragment spawn by this amount, in meters (positive forward, negative for backwards), value is read from parent ammo type.
                Radial = 0f, // Determines starting angle for Degrees of spread above.  IE, 0 degrees and 90 radial goes perpendicular to travel path
                MaxChildren = 0, // number of maximum branches for fragments from the roots point of view, 0 is unlimited
                IgnoreArming = true, // If true, ignore ArmOnHit or MinArmingTime in EndOfLife definitions
                ArmWhenHit = false, // Setting this to true will arm the projectile when its shot by other projectiles.
                AdvOffset = Vector(x: 0, y: 0, z: 0), // advanced offsets the fragment by xyz coordinates relative to parent, value is read from fragment ammo type.
                AdvRotationOffset = Vector2(x: 0, y: 0), // advanced rotation, rotates fragment forward direction relative to parent, value is read from fragment ammo type. X is left/right, Y is up/down. Up is usually relative to the firing block's muzzle
                TimedSpawns = new TimedSpawnDef // disables FragOnEnd in favor of info specified below, unless ArmWhenHit or Eol ArmOnlyOnHit is set to true then both kinds of frags are active
                {
                    Enable = true, // Enables TimedSpawns mechanism
                                   // The ammo MUST be smart for this to be used
                    Interval = 0, // Time between spawning fragments, in ticks, 0 means every tick, 1 means every other
                    StartTime = 0, // Time delay to start spawning fragments, in ticks, of total projectile life
                    MaxSpawns = 1, // Max number of fragment children to spawn
                    Proximity = 1000, // Starting distance from target bounding sphere to start spawning fragments, 0 disables this feature.  No spawning outside this distance
                    ParentDies = true, // Parent dies once after it spawns its last child.
                    PointAtTarget = true, // Start fragment direction pointing at Target
                    PointType = Predict, // Point accuracy, Direct (straight forward), Lead (always fire), Predict (only fire if it can hit)
                    DirectAimCone = 0f, //Aim cone used for Direct fire, in degrees
                    GroupSize = 5, // Number of spawns in each group
                    GroupDelay = 120, // Delay between each group.
                },
            },
            Pattern = new PatternDef
            {
                Patterns = new[] { // If enabled, set of multiple ammos to fire in order instead of the main ammo.
                    "",
                },
                Mode = Fragment, // Select when to activate this pattern, options:
                // Weapon - Pattern will be applied to the weapon firing. Useful for mixed belts like tracer - solid - solid, or for having virtual beams akin to real-virtual (x14)
                // Fragment - Pattern will be applied when the weapon fragments.Can be used for fragment RNG, drones having different weapons, or for having the weapon split off into multiple different fragments
                // Both - Pattern will be applied to both weapon and fragment
                // Never - Turns off this feature

                TriggerChance = 1f, // This is %
                Random = false, // This randomizes the number spawned at once, NOT the list order.
                RandomMin = 1, 
                RandomMax = 1,
                SkipParent = false, // If Mode = Weapon, Skip the Ammo itself, in the list. If mode is fragment this does nothing
                // Note: SkipParent = false has the initial ammo fire, IN ADDITION TO of whatever pattern ammos are spawned per fire event. In other words, it will spawn more than one projectile per fire event minimum
                // If you want something like mixed belts set this to true and manually add this ammo to the list
                PatternSteps = 1, // Number of Ammos activated per round, will progress in order and loop. Ignored if Random = true.
            },
            DamageScales = new DamageScaleDef
            {
                MaxIntegrity = 0f, // Blocks with integrity higher than this value will be immune to damage from this projectile; 0 = disabled.
                DamageVoxels = false, // Whether to damage voxels.
                SelfDamage = false, // Whether to damage the weapon's own grid.
                HealthHitModifier = 0.5, // How much Health to subtract from another projectile on hit; defaults to 1 if zero or less.
                                         // AOE also subtracts this value from projectiles in the radius.
                VoxelHitModifier = 1, // Voxel damage multiplier; defaults to 1 if zero or less.
                Characters = -1f, // Character damage multiplier; defaults to 1 if zero or less.
                // For the following modifier values: -1 = disabled (higher performance), 0 = no damage, 0.01f = 1% damage, 2 = 200% damage.
                FallOff = new FallOffDef
                {
                    Distance = 0f, // Distance at which damage begins falling off.
                    MinMultipler = 0.5f, // Value from 0.0001f to 1f where 0.1f would be a min damage of 10% of base damage.
                },
                Grids = new GridSizeDef //If both of these values are -1, a 4x buff to SG weapons firing at LG and 0.25x debuff to LG weapons firing at SG will apply
                {
                    Large = -1f, // Multiplier for damage against large grids.
                    Small = -1f, // Multiplier for damage against small grids.
                },
                GridSizeForCutoff = new GridSizeDef
                {
                    Large = -1f, // Multiplier for BaseDamageCutoff against large grids.
                    Small = -1f, // Multiplier for BaseDamageCutoff against small grids.
                },
                Armor = new ArmorDef
                {
                    Armor = -1f, // Multiplier for damage against all armor. This is multiplied with the specific armor type multiplier (light, heavy).
                    Light = -1f, // Multiplier for damage against light armor.
                    Heavy = -1f, // Multiplier for damage against heavy armor.
                    NonArmor = -1f, // Multiplier for damage against every else.
                },
                ArmorForCutoff = new ArmorDef
                {
                    Armor = -1f, // Multiplier for BaseDamageCutoff against all armor. This is multiplied with the specific armor type multiplier (light, heavy).
                    Light = -1f, // Multiplier for BaseDamageCutoff against light armor.
                    Heavy = -1f, // Multiplier for BaseDamageCutoff against heavy armor.
                    NonArmor = -1f, // Multiplier for BaseDamageCutoff against every else.
                },
                Shields = new ShieldDef
                {
                    Modifier = 1f, // Multiplier for damage against shields.
                    Type = Default, // Damage vs healing against shields; Default, Heal
                    BypassModifier = -1f, // 0-1 will bypass shields and apply that damage amount as a scaled %.  -1 is disabled.  -2 to -1 will alter the chance of penning a damaged shield, with -2 being a 100% reduction
                    HeatModifier = 1, // scales how much of the damage is converted to heat, negative values subtract heat.
                },
                DamageType = new DamageTypes // Damage type of each element of the projectile's damage; Kinetic, Energy
                {
                    Base = Kinetic, // Base Damage uses this
                    AreaEffect = Energy,
                    Detonation = Energy,
                    Shield = Energy, // Damage against shields is currently all of one type per projectile. Shield Bypass Weapons, always Deal Energy regardless of this line
                },
                Deform = new DeformDef
                {
                    DeformType = HitBlock, // HitBlock- applies deformation to the block that was hit
					   // AllDamagedBlocks- applies deformation to all blocks damaged (for AOE)
					   // NoDeform- applies no deformation
                    DeformDelay = 30, // Time in ticks to wait before applying another deformation event (prevents excess calls for deformation every tick or from multiple sources)
                },
                Custom = new CustomScalesDef
                {
                    SkipOthers = NoSkip, // Controls how projectile interacts with other blocks in relation to those defined here:
                                            //NoSkip - Applies given modifier to the given blocks, and damages other blocks normally
                                            //Exclusive - Projectile will ONLY damage the given blocks, with the given modifier, and skips all other blocks
                                            //Inclusive - Projectile will not damage the given blocks regardless of modifier, and will damage other blocks normally (modifier can be omitted in this case, won't do anything)
                    Types = new[] // List of blocks for options above.
                    {
                        new CustomBlocksDef
                        {
                            SubTypeId = "Test1",
                            Modifier = -1f,
                            CutoffModifier = -1f, // applies to BaseDamageCutoff independently of damage modifiers
                        },
                        new CustomBlocksDef
                        {
                            SubTypeId = "Test2",
                            Modifier = -1f,
                            CutoffModifier = -1f, // applies to BaseDamageCutoff independently of damage modifiers
                        },
                    },
                },
            },
            AreaOfDamage = new AreaOfDamageDef // Note AOE is only applied to the Player/Grid it hit (and nearby projectiles) not nearby grids/players.
            {
                ByBlockHit = new ByBlockHitDef
                {
                    Enable = true,
                    Radius = 5f, // Meters
                    Damage = 5f,
                    Depth = 1f, // Max depth of AOE effect, in meters. 0=disabled, and AOE effect will reach to a depth of the radius value
                    MaxAbsorb = 64000f, // Soft cutoff for damage (total, against shields or grids), except for pooled falloff.  If pooled falloff, limits max damage per block.
                    Falloff = Pooled, // Options:
                    // NoFalloff applies the same damage to all blocks in radius
                    // Linear drops evenly by distance from center out to max radius
                    // Curve drops off damage sharply as it approaches the max radius
                    // InvCurve drops off sharply from the middle and tapers to max radius
                    // Squeeze does little damage to the middle, but rapidly increases damage toward max radius
                    // Pooled damage behaves in a pooled manner that once exhausted damage ceases.
                    // Exponential drops off exponentially.  Does not scale to max radius
                    Shape = Diamond, // Round or Diamond shape.  Diamond is more performance friendly.
                },
                EndOfLife = new EndOfLifeDef
                {
                    Enable = true,
                    Radius = 5f, // Radius of AOE effect, in meters.
                    Damage = 5f,
                    Depth = 1f, // Max depth of AOE effect, in meters. 0=disabled, and AOE effect will reach to a depth of the radius value
                    MaxAbsorb = 64000f, // Soft cutoff for damage (total, against shields or grids), except for pooled falloff.  If pooled falloff, limits max damage per block.
                    Falloff = Pooled, // Options:
                    // NoFalloff applies the same damage to all blocks in radius
                    // Linear drops evenly by distance from center out to max radius
                    // Curve drops off damage sharply as it approaches the max radius
                    // InvCurve drops off sharply from the middle and tapers to max radius
                    // Squeeze does little damage to the middle, but rapidly increases damage toward max radius
                    // Pooled damage behaves in a pooled manner that once exhausted damage ceases.
                    // Exponential drops off exponentially.  Does not scale to max radius
                    ArmOnlyOnHit = false, // Detonation only is available, After it hits something, when this is true. IE, if shot down, it won't explode.
                    MinArmingTime = 100, // In ticks, before the Ammo is allowed to explode, detonate or similar; This affects shrapnel spawning.
                    NoVisuals = false,
                    NoSound = false,
                    ParticleScale = 1,
                    CustomParticle = "particleName", // Particle SubtypeID, from your Particle SBC
					             // If you need to set a custom offset, specify it in the "Hit" particle
                    CustomSound = "soundName", // SubtypeID from your Audio SBC, not a filename.  Enter "None" for no sound, otherwise default explosion sound will play
                    Shape = Diamond, // Round or Diamond shape.  Diamond is more performance friendly.
                }, 
            },
            Ewar = new EwarDef
            {
                Enable = false, // Enables EWAR effects AND DISABLES BASE DAMAGE AND AOE DAMAGE!!
                Type = EnergySink, // EnergySink, Emp, Offense, Nav, Dot, AntiSmart, JumpNull, Anchor, Tractor, Pull, Push, 
                Mode = Effect, // Effect , Field
                Strength = 100f,
                Radius = 5f, // Meters
                Duration = 100, // In Ticks
                StackDuration = true, // Combined Durations
                Depletable = true,
                MaxStacks = 10, // Max Debuffs at once
                NoHitParticle = false,
                /*
                EnergySink : Targets & Shutdowns Power Supplies, such as Batteries & Reactor
                Emp : Targets & Shutdown any Block capable of being powered
                Offense : Targets & Shutdowns Weaponry
                Nav : Targets & Shutdown Gyros or Locks them down
                Dot : Deals Damage to Blocks in radius
                AntiSmart : Effects & Scrambles the Targeting List of Affected Missiles
                AntiSmartv2 : Effects & Scrambles the Targeting List of Affected Missiles.  See ewar section of wiki for specific differences
                JumpNull : Shutdown & Stops any Active Jumps, or JumpDrive Units in radius
                Tractor : Affects target with Physics
                Pull : Affects target with Physics
                Push : Affects target with Physics
                Anchor : Targets & Shutdowns Thrusters
                
                */
                Force = new PushPullDef
                {
                    ForceFrom = ProjectileLastPosition, // ProjectileLastPosition, ProjectileOrigin, HitPosition, TargetCenter, TargetCenterOfMass
                    ForceTo = HitPosition, // ProjectileLastPosition, ProjectileOrigin, HitPosition, TargetCenter, TargetCenterOfMass
                    Position = TargetCenterOfMass, // ProjectileLastPosition, ProjectileOrigin, HitPosition, TargetCenter, TargetCenterOfMass
                    DisableRelativeMass = false,
                    TractorRange = 0,
                    ShooterFeelsForce = false,
                },
                Field = new FieldDef
                {
                    Interval = 0, // Time between each pulse, in game ticks (60 == 1 second), starts at 0 (59 == tick 60).
                    PulseChance = 0, // Chance from 0 - 100 that an entity in the field will be hit by any given pulse.
                    GrowTime = 0, // How many ticks it should take the field to grow to full size.
                    HideModel = false, // Hide the default bubble, or other model if specified.
                    ShowParticle = true, // Show Block damage effect.
                    TriggerRange = 250f, //range at which fields are triggered
                    Particle = new ParticleDef // Particle effect to generate at the field's position.
                    {
                        Name = "", // SubtypeId of field particle effect.
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1, // Scale of effect.
                        },
                    },
                },
            },
            Beams = new BeamDef
            {
                Enable = false, // Enable beam behaviour. Please have 3600 RPM, when this Setting is enabled. Please do not fire Beams into Voxels.
                VirtualBeams = false, // Only one damaging beam, but with the effectiveness of the visual beams combined (better performance).  If you are patterning a damage beam, ensure this is off for the non-AV beam
                ConvergeBeams = false, // When using virtual beams, converge the visual beams to the location of the real beam.
                RotateRealBeam = false, // The real beam is rotated between all visual beams, instead of centered between them.
                OneParticle = false, // Only spawn one particle hit per beam weapon.
                FakeVoxelHitTicks = 0, // If this beam hits/misses a voxel it assumes it will continue to do so for this many ticks at the same hit length and not extend further within this window.  This can save up to n times worth of cpu.
            },
            Trajectory = new TrajectoryDef
            {
                Guidance = None, // Options:
                // None - No guidance or smart behavior. Use for standard shells
                // Remote - not implimented
                // TravelTo - Tracks the aim point of the ammo's target when fired, useful for flak rounds and such
                // Smart - Guided projectile, based on properties in Smarts or Approaches
                // DetectTravelTo - Mines; unknown due to no documentation. Please test these and report results to the discord
                // DetectSmart - Mines; unknown due to no documentation. Please test these and report results to the discord
                // DetectFixed - Mines; unknown due to no documentation. Please test these and report results to the discord
                TargetLossDegree = 80f, // Degrees, Is pointed forward
                TargetLossTime = 0, // 0 is disabled, Measured in game ticks (6 = 100ms, 60 = 1 seconds, etc..).
                MaxLifeTime = 900, // 0 is disabled, Measured in game ticks (6 = 100ms, 60 = 1 seconds, etc..). time begins at 0 and time must EXCEED this value to trigger "time > maxValue". Please have a value for this, It stops Bad things.
                AccelPerSec = 0f, // Acceleration in Meters Per Second. Projectile starts on tick 0 at its parents (weapon/other projectiles) travel velocity.
                DesiredSpeed = 500, // voxel phasing if you go above 5100
                MaxTrajectory = 1000f, // Max Distance the projectile or beam can Travel.
                DeaccelTime = 0, // EWAR & Mines only- time to spend slowing down to stop at end of trajectory.  0 is instant stop
                GravityMultiplier = 0f, // Gravity multiplier, influences the trajectory of the projectile, value greater than 0 to enable. Natural Gravity Only.
                SpeedVariance = Random(start: 0, end: 0), // subtracts value from DesiredSpeed. Be warned, you can make your projectile go backwards.
                RangeVariance = Random(start: 0, end: 0), // subtracts value from MaxTrajectory
                MaxTrajectoryTime = 0, // How long the weapon must fire before it reaches MaxTrajectory.
                TotalAcceleration = 1234.5, // Limits how much acceleration (in m/s) can be applied (aka delta-v), and counts BOTH straight line acceleration and turning.
                                            // Note that drag is not modelled, and projectiles do not constantly "thrust."
                                            // ONLY usable on Smart ammos, and 0 disables
                DragPerSecond = 0f, // Amount of drag (m/s) deducted from the projectile's speed, multiplied by age.  Will not go below zero/negative.  Note that turrets will not be able to reliably account for this with non-smart ammo.
                DragMinSpeed = 0f, // If DragPerSecond is used, the projectiles speed will never go below this value in m/s
                Smarts = new SmartsDef
                {
                    //There are three main steering methods used, determined by which of the next 3 vars have values.  Recommend sticking to DegreesPerSecLimit and leaving the others at zero
                    DegreesPerSecLimit = 15, // Turn rate limit in degrees per second.  Decouples projectile direction from velocity vector, fixing weird sideways/backward slides
                    SteeringLimit = 0, // 0 means no limit, value is in degrees, good starting is 150.  This enable advanced smart "control", cost of 3 on a scale of 1-5, 0 being basic smart.
                    MaxLateralThrust = 0, // 0-1f.  Controls how sharp the projectile may turn, this is the cheaper but less realistic version of SteeringLimit, cost of 2 on a scale of 1-5, 0 being basic smart.

                    Inaccuracy = 0f, // 0 is perfect, hit accuracy will be a random num of meters between 0 and this value.
                    Aggressiveness = 3f, // controls how responsive tracking is, recommended value 3-5.
                    NavAcceleration = 0, // helps influence how the projectile steers, 0 defaults to 1/2 Aggressiveness value or 0 if its 0, a value less than 0 disables this feature. 
                    TrackingDelay = 0, // Measured in Shape diameter units traveled.
                    AccelClearance = false, // Setting this to true will prevent smart acceleration until it is clear of the grid and tracking delay has been met (free fall).
                    MaxChaseTime = 0, // Measured in game ticks (6 = 100ms, 60 = 1 seconds, etc..).
                    OverideTarget = true, // when set to true ammo picks its own target, does not use hardpoint's.
                    CheckFutureIntersection = false, // Utilize obstacle avoidance for drones/smarts
                    FutureIntersectionRange = 0, // Range in front of the projectile at which it will detect obstacle.  If set to zero it defaults to DesiredSpeed + Shape Diameter
                    MaxTargets = 0, // Number of targets allowed before ending, 0 = unlimited, 1 = stay with first target when fired
                    NoTargetExpire = false, // Expire without ever having a target at TargetLossTime
                    Roam = false, // Roam current area after target loss
                    KeepAliveAfterTargetLoss = false, // Whether to stop early death of projectile on target loss
                    OffsetRatio = 0.05f, // The ratio to offset the random direction (0 to 1) 
                    OffsetTime = 60, // how often to offset degree, measured in game ticks (6 = 100ms, 60 = 1 seconds, etc..)
                    OffsetMinRange = 0, // The range from target at which offsets are no longer active
                    FocusOnly = false, // Only target the HUD or AI focused target (this includes changes to the hud-selected target.  Set MaxTargets = 1 to keep it from switching (aka fire and forget)
                    FocusEviction = false, // If FocusOnly and this to true will force smarts to lose target when there is no focus target (IE you must keep the target selected or the projectile will lose the target)
                    ScanRange = 0, // 0 disables projectile screening, the max range that this projectile will be seen at by defending grids (adds this projectile to defenders lookup database). 
                    NoSteering = false, // this disables target follow and instead travel straight ahead (but will respect offsets).
                    MinTurnSpeed = 0, // set this to a reasonable value to avoid projectiles from spinning in place or being too aggressive turing at slow speeds 
                    NoTargetApproach = false, // If true approaches can begin prior to the projectile ever having had a target.
                    AltNavigation = false, // If true this will swap the default navigation algorithm from ProNav to ZeroEffort Miss.  Zero effort is more direct/precise but less cinematic 
                    IgnoreAntiSmarts = false, // If true, this projectiles targeting cannot be interfered with by anti smart EWAR effects
                    InheritShooterSpeed = false, // If true, the speed cap is DesiredSpeed plus the speed inherited from the shooter at launch. Approach SpeedCapMulti > 1 scales only DesiredSpeed; < 1 scales both.
                    BleedInheritedSpeed = false, // Requires InheritShooterSpeed. If true, speed lost to hard turns permanently consumes the inherited speed, down to a cap of DesiredSpeed.
                },
                Approaches = new [] // These approaches move forward and backward in order, once the end condition of the last one is reached it will revert to default behavior. Cost level of 4+, or 5+ if used with steering.
                {
                    /*
                     * What are approaches? How do they interact with other config variables?  What problems do they solve? 
                     *
                     * At the most basic level an "approach" is a collection of variables that allow you, the mod author, to tell the projectile how to "approach"
                     * a desired "destination" (aka position) when certain conditions are met and what to then do once it has arrived.  I say "destination/position" and not "target" on
                     * purpose, while the desired destination may be the "target" it often is not.  Keep in mind that approaches merely "influence" the projectiles path to
                     * a desired position, they do not absolutely determine it.  Instead you are telling the projectile where you want it to go and through which
                     * trajectory it should travel to get there, but ultimately you are setting the desired flight path, you are not the pilot.
                     *
                     * Approaches are an extension of Smarts and these variables are applied ontop of, not in place of, all other config variables. This means anything
                     * you set in other parts of the config will still influence approaches and sometimes in unexpected ways (i.e. trackingDelay or not finding a target
                     * can delay when an approaches begins).  In a few cases approaches have variables that override/alter/extend how non-approach variables behave.
                     *
                     * Approaches will not alter the path of a projectile until its start condition is met (and optionally maintained).  Prior to "starting" the
                     * projectile will behave as it would have had there was no approach defined.  This is also the case once all approaches have completed. 
                     *
                     * Approaches require you to think about projectile navigation in an abstract manner.  This is a good time to restate that you are merely "influencing" the
                     * projectile, you are not controlling/piloting it.  The battlefield is dynamic, always changing, you are setting objectives and providing rules to follow
                     * if certain conditions are met, nothing more.  You must also remember that although you are setting variables like positionB, positionC, elevation, lead
                     * upDirection, forwardDirection etc... these variables merely "influence" the projectiles heading relative to its current position and velocity, they do not
                     * represent its actual source nor destination positions, directions nor elevation.
                     *
                     * Said another way, imagine your projectile half way between its launcher and the "target" and it is at this time that your approach "starts".  If you were
                     * to then draw this scene out visually, you would draw three spheres representing positions which we will call "projectile current position (aka positionA)", "positionB"
                     * and "positionC", where you only get to define the latter two.  You then define two directions, a forward direction and an up direction.  You can
                     * also optionally set a desired "elevation" relative to the up direction and a desired "lead" relative to the forward direction, applied to the positionB and/or
                     * positionC.  Now draw a 1 and 2 that represents the modified positionB and positionC positions (taking into account elevation, lead, and rotations).  Your
                     * projectiles heading will by default attempt to steer to modified C position (2), or alternatively to modified B (1) if you set TrajectoryRelativeToB to true. 
                     */
                    new ApproachDef // * in comments means default
                    {
                        // Start/End behaviors 
                        RestartCondition = MoveToPrevious, // Wait*, MoveToPrevious, MoveToNext, ForceRestart -- A restart condition is when the end condition is reached without having met the start condition. 
                        RestartList = new[] 
                        { // This list is used if RestartCondition is set to ForceRestart and trigger requirement was met. -1 to reset to BEFORE the for approach stage was activated.  First stage is 0, second is 1, etc...
                            new WeightedIdListDef
                            {// If all valid entries (below MaxRuns) role a 0 (i.e. weights are disabled), then the entry with the lowest current "Runs" will be selected, if two or more share lowest runs then the winner is decided by the order below.
                                ApproachId = -1,
                                MaxRuns = 0, // 0 means unlimited, defines how many times this entry can return true. 
                                Weight = Random(0, 99), // The approachId that rolls the highest number will be selected
                                End1WeightMod = 0, // multiplies the weight Start and End value by this number, if both End conditions were true the highest roll between them wins, 0 means disabled
                                End2WeightMod = 0, // If set to double.MaxValue, then if this end condition is met, this entry is chosen immediately; if multiple approaches would be chosen order of highest to lowest
                                End3WeightMod = 0,
                                End4WeightMod = 0,
                                End5WeightMod = 0,
                            },
                            new WeightedIdListDef
                            {
                                ApproachId = 0,
                                MaxRuns = 0,
                                Weight = Random(0, 55),
                                End1WeightMod = 0, 
                                End2WeightMod = 0,
                                End3WeightMod = 0,
                                End4WeightMod = 0,
                                End5WeightMod = 0,
                            },
                            new WeightedIdListDef
                            {
                                ApproachId = 1,
                                MaxRuns = 0,
                                Weight = Random(0, 31.5f),
                                End1WeightMod = 0, 
                                End2WeightMod = 0,
                                End3WeightMod = 0,
                                End4WeightMod = 0,
                                End5WeightMod = 0,
                            },
                        },
                        Operators = StartEnd_And, // Controls how the start and end conditions are matched:  StartEnd_And*, StartEnd_Or, StartAnd_EndOr,StartOr_EndAnd,
                        CanExpireOnceStarted = false, // This stages values will continue to apply until the end conditions are met.
                        ForceRestart = false, // This forces the ReStartCondition when the end condition is met no matter if the start condition was met or not.  

                        // Start/End conditions
                        // Each condition type is either >= or <= the corresponding value defined below.
                        // Ignore(skip this condition), Spawn (always true),
                        // DistanceFromPositionC[<=], DistanceToPositionC[>=] - distance in meters from the defined PositionC
                        // DistanceFromPositionB[<=], DistanceToPositionB[>=] - distance in meters from the defined PositionB
                        // DistanceFromTarget[<=], DistanceToTarget[>=] - distance in meters from the current target
                        // DistanceFromEndTrajectory[<=], DistanceToEndTrajectory[>=] - distance in meters from the end trajectory
                        // Lifetime[>=], DeadTime[<=] - total time alive
                        // MinTravelRequired[>=], MaxTravelRequired[<=] - distance projectile has traveled so far
                        // DesiredElevation(tolerance can be set with ElevationTolerance) - projectile is given value±ElevationTolerance above the defined elevation plane
                        // NextTimedSpawn[<=], SinceTimedSpawn[>=] - time in ticks since the last timed spawn was spawned
                        // RelativeSpawns[>=] - time in ticks since the last timed spawn in this approach was spawned
                        // RelativeLifetime[>=], RelativeDeadTime[<=] - relative time alive
                        // EnemyTargetLoss[>=], ReaquiredTarget[<=] - time in ticks the projectile has no target
                        // RelativeHealthLost[>=], HealthRemaining[<=] - current HP
                        // EnemySeekersGreaterThanEqualTo[>=], EnemySeekersLessThanEqualTo[<=] - number of enemy Smart munitions targeting this munition
                        StartCondition1 = Lifetime, 
                        
                        StartCondition2 = Ignore,

                        EndCondition1 = DesiredElevation,
                        EndCondition2 = Ignore,
                        EndCondition3 = Ignore,
                        EndCondition4 = Ignore,
                        EndCondition5 = Ignore,
                        // Start/End thresholds -- both conditions are evaluated before activation, use Ignore to skip
                        Start1Value = 60,
                        Start2Value = 0,

                        End1Value = 1000, 
                        End2Value = 0,
                        End3Value = 0,
                        End4Value = 0,
                        End5Value = 0,

                        // Special triggers when the start/end conditions are met
                        // DoNothing
                        // EndProjectile - Despawns the projectile
                        // EndProjectileOnRestart - Despawns the projectile if end conditions are met before start conditions
                        // StorePositionA, StorePositionB, StorePositionC - Stores this position for later use
                        // Refund - Triggers refund actions based on HeatRefund and ReloadRefund (those two wil do nothing if this is not set)
                        // ForceRetarget - Forces the projectile to do a target calculation
                        StartEvent = DoNothing, 
                        EndEvent = DoNothing,  
                        
                        // Stored "Local" positions are always relative to the shooter and will remain true even if the shooter moves or rotates.

                        // Relative positions and directions (relative to projectile current position aka PositionA)
                        Forward = ForwardElevationDirection, // ForwardElevationDirection*, ForwardRelativeToBlock, ForwardRelativeToShooter, ForwardRelativeToGravity, ForwardTargetDirection, ForwardTargetVelocity, ForwardStoredStartPosition, ForwardStoredEndPosition, ForwardStoredStartLocalPosition, ForwardStoredEndLocalPosition, ForwardOriginDirection    
                        Up = UpRelativeToBlock, // UpRelativeToBlock*, UpRelativeToShooter, UpRelativeToGravity, UpTargetDirection, UpTargetVelocity, UpStoredStartPosition, UpStoredEndPosition, UpStoredStartLocalPosition, UpStoredEndLocalPosition, UpOriginDirection, UpElevationDirection
                        PositionB = Surface, // Origin*, Shooter, Target, Surface, MidPoint, PositionA, Nothing, StoredStartPosition, StoredEndPosition, StoredStartLocalPosition, StoredEndLocalPosition
                        PositionC = StoredStartPosition, 
                        Elevation = Surface, 
                        
                        //
                        // Control if the vantagepoints update every frame or only at start.
                        //
                        AdjustForward = true, // adjust forwardDir overtime.
                        AdjustUp = true, // adjust upDir overtime
                        AdjustPositionB = false, // Updated the position overtime.
                        AdjustPositionC = false, // Update the position overtime.
                        LeadRotateElevatePositionB = false, // Add Lead, Rotation and DesiredElevation to PositionB
                        LeadRotateElevatePositionC = false, // Add Lead, Rotation and DesiredElevation to PositionC
                        TrajectoryRelativeToB = false, // If true the projectiles immediate trajectory will be relative to PositionB instead of PositionC (e.g. quick response to elevation changes relative to PositionB position assuming that position is closer to PositionA)
                        ElevationRelativeToC = false, // If true the projectiles desired elevation will be relative to PositionC instead of PositionB (e.g. quick response to elevation changes relative to PositionC position assuming that position is closer to PositionA)
                        // Tweaks to vantagepoint behavior
                        AngleOffset = 0, // value 0 - 1, rotates the Updir and ForwardDir
                        AngleVariance = Random(0, 0), // added to AngleOffset above, values of 0,0 disables feature
                        ElevationTolerance = 0, // adds additional tolerance (in meters) to meet the Elevation condition requirement.  *note* collision size is also added to the tolerance
                        TrackingDistance = 100, // Minimum travel distance before projectile begins racing to heading
                        DesiredElevation = 100, // The desired elevation relative to reference position 
                        // Storage Values
                        StoredStartId = 0, // Which approach id the the start storage was saved in, if any.
                        StoredEndId = 0, // Which approach id the the end storage was saved in, if any.
                        StoredStartType = PositionA, // Uses same values as PositionB/PositionC/Elevation
                        StoredEndType = Target,
                        // Controls the leading behavior
                        LeadDistance = 40, // Add additional "lead" in meters to the trajectory (project in the future), this will be applied even before TrackingDistance is met. 
                        PushLeadByTravelDistance = true, // the follow lead position will move in its point direction by an amount equal to the projectiles travel distance.

                        // Modify speed and acceleration ratios while this approach is active
                        AccelMulti = 1.5, // Modify default acceleration by this factor
                        DeAccelMulti = 0, // Modifies your default deacceleration by this factor
                        TotalAccelMulti = 0, // Modifies your default totalacceleration by this factor
                        SpeedCapMulti = 0.5, // Limit max speed to this factor, must keep this value BELOW default maxspeed (1).

                        // navigation behavior 
                        Orbit = false, // Orbit the Position
                        OrbitRadius = 0, // The orbit radius to extend between the projectile and the Position (target volume + this value)
                        OffsetMinRadius = 0, // Min Radius to offset from Position.  
                        OffsetMaxRadius = 0, // Max Radius to offset from Position.  
                        OffsetTime = 0, // How often to change the offset radius.
                        
                        // Other
                        NoTimedSpawns = false, // When true timedSpawns will not be triggered while this approach is active.
                        DisableAvoidance = false, // Disable futureIntersect.
                        IgnoreAntiSmart = false, // If set to true, antismart cannot change this approaches target.
                        HeatRefund = 0, // how much heat to refund when related EndEvent/StartEvent is met.
                        ReloadRefund = false, // Refund a reload (for max reload).
                        ToggleIngoreVoxels = false, // Toggles whatever the default IgnoreVoxel value to its opposite. 
                        SelfAvoidance = false, // If this and FutureIntersect is enabled then projectiles will actively avoid the parent grids.
                        TargetAvoidance = false, // If this and FutureIntersect is enabled then projectiles will actively avoid the target.
                        SelfPhasing = false, // If enabled the projectiles can phase through the parent grids without doing damage or dying.
                        SwapNavigationType = false, // This will swap to other navigation  (i.e. the alternate of what is set in smart, ProNav vs ZeroEffort) 
                        DockOnEnd = false, // If true in the end stage where EndProjectile or Refund is called, EOL AV and frag spawning will be suppressed
                        // Audio/Visual Section
                        AlternateParticle = new ParticleDef // if blank it will use default, must be a default version for this to be useable. 
                        {
                            Name = "", 
                            Offset = Vector(x: 0, y: 0, z: 0),
                            DisableCameraCulling = false,// If not true will not cull when not in view of camera, be careful with this and only use if you know you need it
                            Extras = new ParticleOptionDef
                            {
                                Scale = 1,
                            },
                        },
                        StartParticle = new ParticleDef // Optional particle to play when this stage begins
                        {
                            Name = "",
                            Offset = Vector(x: 0, y: 0, z: 0),
                            DisableCameraCulling = false,// If not true will not cull when not in view of camera, be careful with this and only use if you know you need it
                            Extras = new ParticleOptionDef
                            {
                                Scale = 1,
                            },
                        },
                        AlternateModel = "", // Define only if you want to switch to an alternate model in this phase
                        AlternateSound = "BoosterStageSound", // if blank it will use default, must be a default version for this to be useable. 

                        ModelRotateTime = 0, // If this value is greater than 0 then the projectile model will rotate to face the target, a value of 1 is instant (in ticks).
                        AlternateModelForwardUp = false, // If true, then rather than rotate towards the target the model will rotate towards the desired forward and up directions
                        ModelMaximumAngleToRotate = 0, // If greater than zero, then instead of model rotate time this defines the maximum amount of degrees per second the model can rotate to face wherever its facing.
                                                       // This is a much more expensive version of ModelRotateTime, and ignores it if nonzero. Requires AlternateModelForwardUp to function.
                                                       // Will not rotate the model back smoothly unless AlternateModelForwardUp = true on the next approach with ModelForwards, ModelUp = ModelNone, and a nonzero value for this.
                                                       // Do not use this on the first approach or it will break.
                        // The following are valid for both ModelForwards and ModelUp
                        // ModelNone - Don't do anything. If used for forwards, has the model not rotate
                        // ModelRelativeToGravity - Use the projectile's closest planet's gravity
                        // ModelTargetDirection - Use the direction from the projectile to the target. If this is used for forwards its the same as if AlternateModelForwardUp = false
                        // ModelTargetPredictedDirection - Use the direction from the projectile to where the target would be if you were trying to hit it with this projectile's defined fragment (if any - if none same as above)
                        // ModelTargetVelocity - Use the projectile's target's velocity
                        // ModelStoredStartPosition - If a start position was saved at StartEvent then use the direction from the stored position to the launcher for it. This position is absolute and will not update if the launcher's position changes.
                        // ModelStoredEndPosition - If a end position was saved at EndEvent then use the direction from the stored position to the launcher for it. This position is absolute and will not update if the launcher's position changes.
                        // ModelStoredStartLocalPosition - If a local start position was saved at StartEvent then use the direction from the stored position to the launcher for it. This position is relative and will update if the launcher's positon changes.
                        // ModelStoredEndLocalPosition - If a local end position was saved at EndEvent then use the direction from the stored position to the launcher for it. This position is relative and will update if the launcher's positon changes.
                        // ModelRelativeToShooterForwards - Use the forwards direction of the block the projectile originated from. This is updated if the block rotation changes.
                        // ModelRelativeToShooterUp - Use the up direction of the block the projectile originated from. This is updated if the block rotation changes.
                        // ModelRelativeToOriginDirection - Use the direction from the projectile to its origin.
                        // ModelOriginForwards - Use the direction the projectile was facing when it spawned.
                        // ModelOriginUp - Use the up direction the projectile had when it spawned.
                        // ModelAcceleration - Use the projectile's acceleration vector for up. If the projecile is in gravity, it will be subtracted from it - aka if the projectile isn't globally accelerating the "acceleration" value will point up rather than be zero. Useful for "aircraft" up.
                        ModelForwards = ModelTargetPredictedDirection,
                        ModelUp = ModelAcceleration,
                    },
                },
                Mines = new MinesDef  // Note: This is being investigated. Please report to Github, any issues.
                {
                    DetectRadius = 0,
                    DeCloakRadius = 0,
                    FieldTime = 0,
                    Cloak = false,
                    Persist = false,
                },
            },
            AmmoGraphics = new GraphicDef
            {
                ModelName = "", // Model Path goes here.  "\\Models\\Ammo\\Starcore_Arrow_Missile_Large"
                VisualProbability = 1f, // 0-1 % chance of AV appearing (controls all audio AND visual)
                ShieldHitDraw = false,
                Decals = new DecalDef
                {
                    MaxAge = 3600,
                    Map = new[]
                    {
                        new TextureMapDef
                        {
                            HitMaterial = "Metal",
                            DecalMaterial = "GunBullet",
                        },
                        new TextureMapDef
                        {
                            HitMaterial = "Glass",
                            DecalMaterial = "GunBullet",
                        },
                    },
                },
                Particles = new AmmoParticleDef
                {
                    Ammo = new ParticleDef
                    {
                        Name = "", //ShipWelderArc
                        Offset = Vector(x: 0, y: 0, z: 0),
                        DisableCameraCulling = false,// If true will not cull when not in view of camera, be careful with this and only use if you know you need it
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                        },
                    },
                    Eject = new ParticleDef //Ensure you have the Ejection definition as well.  When it is set to particle, it references this field
                    {
                        Name = "",
                        Offset = Vector(x: 0, y: 0, z: 0),
                        DisableCameraCulling = false, // If true will not cull when not in view of camera, be careful with this and only use if you know you need it
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                            HitPlayChance = 1f, // 0-1% chance the particle is shown
                        },
                    },
                    WeaponEffect1Override = new ParticleDef //Optional ammo-level override for Effect1 used when a weapon fires.  Delete this section or leave name blank to disable
                    {
                        Name = "Muzzle_Flash_Large", // SubtypeId of muzzle particle effect.
                        Offset = Vector(x: 0, y: 0, z: 0), // Offsets the effect from the muzzle empty.
                        DisableCameraCulling = false, // If true will not cull when not in view of camera, be careful with this and only use if you know you need it
                        Extras = new ParticleOptionDef
                        {
                            Loop = false, // Set this to the same as in the particle sbc!
                            Restart = false, // Whether to end a looping effect instantly when firing stops.
                            MaxDistance = 800,
                            MaxDuration = 0,
                            Scale = 1f, // Scale of effect.
                        },
                    },
                    Hit = new ParticleDef
                    {
                        Name = "",
                        ApplyToShield = true,
                        Offset = Vector(x: 0, y: 0, z: 0), // Note you can alter the directionality by passing different options:
                                                           // Vector(double.MinValue, double.MinValue, double.MinValue), will align the "Up" direction of the particle opposite gravity.  Note this is computationally expensive and should not be used with rapid fire weapons
                                                           // Vector(double.MaxValue, double.MaxValue, double.MaxValue), will align the "Forward" direction of the particle opposite the trajectory it was going when it hit
                        DisableCameraCulling = false, // If true, will always draw particle even if off screen, regardless of distance
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                            HitPlayChance = 1f, // 0-1% chance the particle is shown
                            MaxDistance = 0, // Max distance from camera to draw particle (will always be drawn within 600m)
                        },
                    },
                    ShieldHit = new ParticleDef //Optional particle for shield hit events (if used, this will play even if your regular hit has ApplyToShield = true).  Note that offset is ignored and figured by WC to rotate the particle to align to the shield
                    {
                        Name = "",
                        DisableCameraCulling = false, // If true, will always draw particle even if off screen, regardless of distance
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                            HitPlayChance = 1f, // 0-1% chance the particle is shown
                            MaxDistance = 0, // Max distance from camera to draw particle (will always be drawn within 600m)
                        },
                    },
                    VoxelHit = new ParticleDef //Optional particle for voxel hit events.  Note that offset is ignored and WC will align the "Up" direction of the particle opposite gravity if gravity is present.  
                    {
                        Name = "",
                        DisableCameraCulling = false, // If true, will always draw particle even if off screen, regardless of distance
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                            HitPlayChance = 1f, // 0-1% chance the particle is shown
                            MaxDistance = 0, // Max distance from camera to draw particle (will always be drawn within 600m)
                        },
                    },
                    WaterHit = new ParticleDef //Optional particle for water hit events.  Note that offset is ignored and WC will align the "Up" direction of the particle opposite gravity.  
                    {
                        Name = "",
                        DisableCameraCulling = false, // If true, will always draw particle even if off screen, regardless of distance
                        Extras = new ParticleOptionDef
                        {
                            Scale = 1,
                            HitPlayChance = 1f, // 0-1% chance the particle is shown
                            MaxDistance = 0, // Max distance from camera to draw particle (will always be drawn within 600m)
                        },
                    },
                },
                Lines = new LineDef
                {
                    ColorVariance = Random(start: 0.75f, end: 2f), // multiply the color by random values within range.
                    WidthVariance = Random(start: 0f, end: 0f), // adds random value to default width (negatives shrinks width)
                    DropParentVelocity = false, // If set to true will not take on the parents (grid/player) initial velocity when rendering.

                    Tracer = new TracerBaseDef
                    {
                        Enable = true, // If this is false, Trail is also not used.
                                       // If you want tracer but no trail, set width and color here to zero to disable tracer render while keeping trail
                        Length = 5f, // Length in meters to draw the tracer, goes from projectile center to projectile backwards * length
                        Width = 0.1f, // Width in arbitrary keen™ units
                        Color = Color(red: 3f, green: 2f, blue: 1f, alpha: 1f), // RBG 255 is Neon Glowing, 100 is Quite Bright.
                                                                             // For no glow, use 0-1
                        FactionColor = DontUse,
                        // FactionColor Options:
                        // DontUse - uses the defined Color
                        // Foreground - uses the user defined Icon Hue in their faction icon
                        // Background - uses the user defined Hue in their faction icon
                        VisualFadeStart = 0, // Number of ticks the weapon has been firing before projectiles begin to fade their color
                        VisualFadeEnd = 0, // How many ticks after fade began before it will be invisible.
                        AlwaysDraw = false, // Prevents this tracer from being culled.  Only use if you have a reason too (very long tracers/trails).
                        Textures = new[] {// WeaponLaser, ProjectileTrailLine, WarpBubble, etc..
                            "WeaponLaser", // Please always have this Line set, if this Section is enabled.
                        },
                        TextureMode = Normal,
                        // Normal - only use the first texture SubtypeID
                        // Cycle - Cycles through every texture and then goes back to the beginning(0, 1, 2, ..., n, 0, 1, 2)
                        // Wave - Goes from start to finish and then back to start(0, 1, 2, ..., n, n - 1, n - 2, ..., 2, 1, 0)
                        // Chaos - Random selection
                        Segmentation = new SegmentDef
                        {
                            Enable = false, // If true Tracer TextureMode is ignored
                            Textures = new[] {
                                "", // Please always have this Line set, if this Section is enabled.
                            },
                            SegmentLength = 0f, // Uses the values below.
                            SegmentGap = 0f, // Uses Tracer textures and values
                            Speed = 1f, // meters per second
                            Color = Color(red: 1, green: 2, blue: 2.5f, alpha: 1),
                            FactionColor = DontUse,
                            // FactionColor Options:
                            // DontUse - uses the defined Color
                            // Foreground - uses the user defined Icon Hue in their faction icon
                            // Background - uses the user defined Hue in their faction icon
                            WidthMultiplier = 1f,
                            Reverse = false, 
                            UseLineVariance = true,
                            WidthVariance = Random(start: 0f, end: 0f),
                            ColorVariance = Random(start: 0f, end: 0f)
                        }
                    },
                    Trail = new TrailDef
                    {
                        Enable = false,
                        AlwaysDraw = false, // Prevents this tracer from being culled. Only use if you have a reason too (very long tracers/trails).
                        Textures = new[] {
                            "", // Please always have this Line set, if this Section is enabled.
                        },
                        TextureMode = Normal,
                        // Normal - only use the first texture SubtypeID
                        // Cycle - Cycles through every texture and then goes back to the beginning(0, 1, 2, ..., n, 0, 1, 2)
                        // Wave - Goes from start to finish and then back to start(0, 1, 2, ..., n, n - 1, n - 2, ..., 2, 1, 0)
                        // Chaos - Random selection
                        DecayTime = 3, // In Ticks. 1 = 1 Additional Tracer generated per motion, 33 is 33 lines drawn per projectile. Keep this number low.
                        Color = Color(red: 0f, green: 0f, blue: 1f, alpha: 1f),
                        FactionColor = DontUse, // DontUse, Foreground, Background. In game, Hue = Background, Icon Hue = Foreground
                        Back = false,
                        CustomWidth = 0f, // Same as Tracer Width for the Trail at t=0
                        UseWidthVariance = false, // Use above defined WidthVariance
                        UseColorFade = true, // Instead of fading via reducing line width (lerp from CustomWidth to 0), reduces color to black and transparent
                    },
                    OffsetEffect = new OffsetEffectDef
                    {
                        //This allows for lightning-like effects on the base tracer only, NOT trail.

                        MaxOffset = 0,// 0 offset value disables this effect, determines how far the offset is from the projectile.
                        MinLength = 0.2f,
                        MaxLength = 3, // MinLength and MaxLength determine the minimum and maximum length between segments.
                                       // Note that smaller values on large tracers mean that many more billboards are used per projectile, see above.
                                       // Divide Tracer Length by MinLength to get the maximum amount of billboards seen per tick.

                        // Note: The segmentation starts at the back of the projectile (or start of the beam) and so long as there is some distance left of the tracer to cover with
                        // OffsetEffect then it will fill it without regard to how much distance is left. In other words, this effect can overshoot the front of the projectile (or end of the beam).
                    },
                },
                AdvancedLines = new AdvBillboardsDef // This is only for when you need multiple trails, lines, and/or need them offsetted, or if your trail needs to be super long and you don't want 1000 billboards.
                {                                    // 99% of the time this is not needed and should be removed
                    Enable = false, // No effect for beam weapons
                    UseModelRotation = false, // If true, and if the projectile has a model defined, then use that model's world matrix for use here rather than velocity for forwards and origin up for up
                                              // (aka. orient the offset vectors to the projectile's model rather than velocity)
                    // Any position (P0-P3) has +X = right, +Y = up, +Z = backwards. Up is muzzle up when the weapon fired and can be rotated. Forwards is projectile velocity, unless UseModelRotation = true
                    AdvLines = new[]
                    {
                        // Each line defined here will be drawn from P0 to P1 according to the settings relative to the projectile, and will not reference eachother
                        new Line
                        {
                            P0 = Vector(x: 0f, y: 0f, z: 0f), // Start of the line
                            P0RandomOffset = 0f, // Applies a random offset to the start position in any direction up to this amount
                            P1 = Vector(x: 0f, y: 0f, z: 0f), // End of the line
                            P1RandomOffset = 0f, // Applies a random offset to the end positon in any direction up to this amount

                            Color = Color(red: 1f, green: 1f, blue: 1f, alpha: 1f), // Color of the line
                            FactionColor = DontUse,
                            // FactionColor Options:
                            // DontUse - uses the defined Color
                            // Foreground - uses the user defined Icon Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // Background - uses the user defined Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // For Foreground/Background as an example, lets say we're using foreground and the user faction has a hue of 191°H 100%S, 71%V (cyan-ish (#0094b6)).
                            // Converted to a color here that would be 0R, 0.580G, 0.714B, 1A --> 0R, 58.0G, 71.4B, 1A
                            // If the color you defined is 500R, 0.5G, 2B, 0.05A, then the new color would be 0*500R, 58.0*0.5G, 71.4*2B, 1*0.05A = 0R, 29.0G, 142.8B, 0.05A
                            // This is different to how standard lines do it, they just do the multiply by 100 step, and is done so you can scale down/up colors
                            BlendType = Standard,
                            // BlendType Options:
                            // Standard
                            // AdditiveBottom
                            // AdditiveTop
                            // LDR
                            // PostPP
                            // SDR
                            Materials = new[] { // Material texture of the given line. WeaponLaser, ProjectileTrailLine, WarpBubble, etc. Progresses from top to bottom every time a new line is generated
                                "ProjectileTrailLine",
                            }, 
                            Width = 1f, // Width in arbitrary keen™ units

                            WidthFade = true, // If true, will lerp Width to 0 as time approaches TimeRendered. Does nothing for TimeRendered = 1
                            ColorFade = false, // If true, will lerp Color to 0 as time approaches TimeRendered. Does nothing for TimeRendered = 1
                            VelocityInheritence = 0f, // If not zero, the line will inherit that velocity multiplied by this amount
                            AlwaysDraw = false,  // If true, prevents this tracer from being culled. Only use if you have a reason too (very individual lines)! Position used to test is midpoint of each segment
                            
                            MinViewDistance = 0f, // If greater than zero, then the line will not be scheduled, if the distance between the current camera position and the PROJECTILE position is less than this
                            MaxViewDistance = 0f, // If greater than zero, then the line will not be scheduled, if the distance between the current camera position and the PROJECTILE position is greater than this
                            // Scheduling to be drawn means that the line will be processed as if it were to be drawn. If its not scheduled then it will never appear
                            // (ie. if a TimeRendered = 120 line isn't scheduled then it will never appear. If it is just offscreen culled then looking back will be as if it was always there)
                            // You can use these to make a crude LOD system
                            DelayBetweenSpawns = 0, // Number of ticks between a new line being drawn. 0 means every tick, 1 means every other, etc.
                            DelayBetweenSpawnsOffset = 0, // Offset the delay between spawns counter by this amount.
                                                          // For example, if DelayBetweenSpawns = 2. in ticks normally would Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 1 then in ticks it wouldbe Skip, Skip, Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 2 then in ticks it wouldbe Skip, Spawn, Skip, Skip, Spawn, Skip, etc.
                            TimeRendered = 1, // In Ticks. 1 = 1 line generated per projectile, 33 is 33 lines drawn per projectile per line. Keep this number low. If this is zero it defaults to 1

                            OnlyDrawIfAccelerationAligned = false, // If true, then the line will only be drawn/scheduled if the projectile's acceleration dotted with the line direction is above the below value (P1 - P0)
                            AccelerationDotReq = 0f, // Only used if above is true. This will define the required dot product value. Note that neither acceleration or the line length is normalized beforehand!
                            LengthAffectedByAccelAlignment = false, // If true, then P1 will be scaled down to P0 based off of the absolute value of the acceleration dot product
                                                                    // Distance from P0-P1 will be the maximum length drawn, and for the dot product the line direction will be normalized for the dot product as well.
                                                                    // This will also scale width accordingly
                            AccelAccountForGrav = false, // If true, then the acceleration vector will be as if the projectile was also countering gravity.
                            AccelerationSizeMultiplier = 1f, // This multiplies acceleration length accordingly. This value MUST be nonzero
                            // All of these acceleration settings are designed to be used for thrusters on drones/missiles if you couldn't tell

                            RotateSpeed = 0, // Rotates the definition's positions around the Z axis (forward) counter clock wise by this amount in degrees per second.
                        }
                    },
                    AdvTrails = new[]
                    {
                        // Each line defined here will be drawn from P0 of last tick to P0 of this tick relative to the projectile
                        // This does not support velocity inheritance in order to not have to iterate through all trails
                        new Trail
                        {
                            P0 = Vector(x: 0f, y: 0f, z: 0f), // Offset from projectile center
                            P0RandomOffset = 0f, // Applies a random offset to the start position in any direction up to this amount. Note that trails will be contiguous, so any offset from last tick will be kept the same

                            Color = Color(red: 1f, green: 1f, blue: 1f, alpha: 1f),  // Color of the trail
                            FactionColor = DontUse,
                            // FactionColor Options:
                            // DontUse - uses the defined Color
                            // Foreground - uses the user defined Icon Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // Background - uses the user defined Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // For Foreground/Background as an example, lets say we're using foreground and the user faction has a hue of 191°H 100%S, 71%V (cyan-ish (#0094b6)).
                            // Converted to a color here that would be 0, 0.580, 0.714, 1 --> 0, 58.0, 71.4, 1
                            // If the color you defined is 500, 0.5, 2, 0.05, then the new color would be 0*500, 58.0*0.5, 71.4*2, 1*0.05 = 0, 29.0, 142.8, 0.05
                            // This is different to how standard lines do it, they just do the multiply by 100 step, and is done so you can scale down/up colors
                            BlendType = Standard,
                            // BlendType Options:
                            // Standard
                            // AdditiveBottom
                            // AdditiveTop
                            // LDR
                            // PostPP
                            // SDR
                            Materials = new[] { // Material texture of the given line. WeaponLaser, ProjectileTrailLine, WarpBubble, etc. Progresses from top to bottom every time a new line is generated
                                "WeaponLaser",
                            },
                            Width = 1f, // Width in arbitrary keen™ units

                            WidthFade = true, // If true, will lerp Width to 0 as time approaches TimeRendered. Does nothing for TimeRendered = 1
                            ColorFade = false, // If true, will lerp Color to 0R, 0G, 0B, 0A as time approaches TimeRendered. Does nothing for TimeRendered = 1
                            AlwaysDraw = false,  // If true, prevents this tracer from being culled. Only use if you have a reason too (very individual lines)! Position used to test is midpoint of each segment.
                                                 // If you're using this because `DelayBetweenSpawns` is large, reduce `DelayBetweenSpawns` over setting this to true.
                            
                            MinViewDistance = 0f, // If greater than zero, then the current trail line will not be spawned, if the distance between the current camera position and the PROJECTILE position is less than this
                            MaxViewDistance = 0f, // If greater than zero, then the  current trail line will not be spawned, if the distance between the current camera position and the PROJECTILE position is greater than this
                            // Spawning means that the line will be processed as if it were to be drawn. If its not spawned then it will never appear
                            // (ie. if a TimeRendered = 120 line isn't spawned then it will never appear. If it is just offscreen culled then looking back will be as if it was always there)
                            // You can use these to make a crude LOD system
                            DelayBetweenSpawns = 1, // Number of ticks between a new line being drawn. 0 means every tick, 1 means every other, etc.
                                                    // When a new line is not being drawn, the previous trail line will be extended to the new projectile position
                                                    // Use when possible, especially for unguided projectiles with straight trails
                                                    // For best results, keep DelayBetweenSpawns + 1 a clean multiple of TimeRendered (in this case a value of 1+1=2 divides 10 evenly into 5 lines
                            DelayBetweenSpawnsOffset = 0, // Offset the delay between spawns counter by this amount.
                                                          // For example, if DelayBetweenSpawns = 2. in ticks normally would Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 1 then in ticks it wouldbe Skip, Skip, Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 2 then in ticks it wouldbe Skip, Spawn, Skip, Skip, Spawn, Skip, etc.
                            TimeRendered = 10, // In Ticks. 1 = 1 line generated per projectile, 33 is 33 lines drawn per projectile per trail. Keep this number low, although it can be offset with DelayBetweenSpawns. If this is zero it defaults to 1

                            RotateSpeed = 0f, // Rotates the definition's positions around the Z axis (forward) counter clock wise by this amount in degrees per second.
                            
                        }
                    },
                    Billboards = new[]
                    {
                        // A much more manual experience
                        // This only supports rendering constantly as this is directly used to construct the billboard and is not stored
                        new Billboard
                        {
                            // Positions of the quad corners relative to the projectile
                            // If you want a triangle instead of a quad, set P3 equal to P2. This is a performance optimization.
                            P0 = Vector(x: 0f, y: 0f, z: 0f),
                            P1 = Vector(x: 0f, y: 0f, z: 0f),
                            P2 = Vector(x: 0f, y: 0f, z: 0f),
                            P3 = Vector(x: 0f, y: 0f, z: 0f),

                            Color = Color(red: 1f, green: 1f, blue: 1f, alpha: 1f), // Color of the billboard
                            FactionColor = DontUse,
                            // FactionColor Options:
                            // DontUse - uses the defined Color
                            // Foreground - uses the user defined Icon Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // Background - uses the user defined Hue in their faction icon color * 100 (except A) componentwise multiplied by the defined color
                            // For Foreground/Background as an example, lets say we're using foreground and the user faction has a hue of 191°H 100%S, 71%V (cyan-ish (#0094b6)).
                            // Converted to a color here that would be 0R, 0.580G, 0.714B, 1A * 100 --> 0R, 58.0G, 71.4B, 1A
                            // If the color you defined is 500R, 0.5G, 2B, 0.05A, then the new color would be 0*500R, 58.0*0.5G, 71.4*2B, 1*0.05A = 0R, 29.0G, 142.8B, 0.05A
                            // This is different to how standard lines do it, they just do the multiply by 100 step, and is done to enable scaling up/down color channels
                            BlendType = Standard,
                            // BlendType Options:
                            // Standards
                            // AdditiveBottom
                            // AdditiveTop
                            // LDR
                            // PostPP
                            // SDR
                            Materials = new[] { // Material texture of the given billboard. Progresses from top to bottom
                                "MaterialSquare",
                            },

                            DelayBetweenSpawns = 0, // Number of ticks between each billboard being drawn. 0 means every tick, 1 means every other, etc.
                            DelayBetweenSpawnsOffset = 0, // Offset the delay between spawns counter by this amount.
                                                          // For example, if DelayBetweenSpawns = 2. in ticks normally would Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 1 then in ticks it wouldbe Skip, Skip, Spawn, Skip, Skip, Spawn, etc.
                                                          // If DelayBetweenSpawnsOffset = 2 then in ticks it wouldbe Skip, Spawn, Skip, Skip, Spawn, Skip, etc.

                            MinViewDistance = 0f, // If greater than zero, then the billboard will not be drawn, if the distance between the current camera position and the PROJECTILE position is less than this
                            MaxViewDistance = 0f, // If greater than zero, then the billboard will not be drawn, if the distance between the current camera position and the PROJECTILE position is greater than this
                            // You can use these to make a crude LOD system

                            RotateSpeed = 0f, // Rotates the definition's positions around the Z axis (forward) counter clock wise by this amount in degrees per second.
                        }
                    }
                },
            },
            AmmoAudio = new AmmoAudioDef
            {
                TravelSound = "", // SubtypeID for your Sound File. Travel is sound generated around your projectile in flight
                HitSound = "", // Default hit sound, used unless optional hit sounds below are populated.  MUST HAVE A VALUE FOR ANY HIT SOUND TO WORK! 
                ShotSound = "", // Sound when fired
                OverrideShotSound = false, // When true, will use this ammo's ShotSound regardless of the given weapon's shot sound, rather than only using ShotSound if the weapon's shot sound is ""
                ShieldHitSound = "", // Shield hit
                PlayerHitSound = "", // Player character hit
                VoxelHitSound = "", // Voxel hit
                FloatingHitSound = "", // Floating object hit (IE components floating in space)
                WaterHitSound = "", // Water hit sound, if Water Mod is present
                HitPlayChance = 0.5f, //0-1% chance for any hit sound to play
                HitPlayShield = true, //Including chance above, determines if the ShieldHitSound (or if ShieldHitSound is blank, default HitSound) will play for shield hits
            },
            Ejection = new EjectionDef // Optional Component, allows generation of Particle or Item (Typically magazine), on firing, to simulate Tank shell ejection
            {
                Type = Particle, // Particle or Item (Inventory Component).  Particle will refer to Particles.Eject for settings
                Speed = 100f, // Speed inventory is ejected from in dummy direction in meters per second
                SpawnChance = 0.5f, // chance of triggering effect (0 - 1)
                SpeedVariance = Random(start: 0f, end: 0f), //Random range added to speed of ejected item, in meters per second
                DirectionVariance = Random(start: 0f, end: 0f), //Random range added to each component of the ejector dummy position (try 0-1)
                Rotation = Vector(0, 0, 0), //Rotation amount, radians per second per axis (try 50 in Z axis as a start)
                RotationVariance = Random(start: 0f, end: 0f), //Random range added to each component of the rotation vector

                CompDef = new ComponentDef
                {
                    ItemName = "", // InventoryComponent name
                    ItemLifeTime = 0, // how long item should exist in world
                    Delay = 0, // delay in ticks after shot before ejected
                }
            }, // Don't edit below this line
        };

      

 private AmmoDef AmmoType2 => new AmmoDef // Your ID, for slotting into the Weapon CS --- This ammo has been stripped to a minimal config as an example
        {
            AmmoMagazine = "Energy", 
            AmmoRound = "Ammo 2", 
            HybridRound = false, 
            EnergyCost = 0.1f, 
            BaseDamage = 111f, 
            Health = 1,
            HardPointUsable = true, 
            EnergyMagazineSize = 1, 

            AreaOfDamage = new AreaOfDamageDef
            {
                EndOfLife = new EndOfLifeDef
                {
                    Enable = true,
                    Radius = 5f, 
                    Damage = 5f,
                    Depth = 1f,
                    MaxAbsorb = 0f,
                    Falloff = Squeeze, 
                    MinArmingTime = 100, 
                    ParticleScale = 1,
                    CustomParticle = "particleName",
                    CustomSound = "soundName", 
                }, 
            },
            Trajectory = new TrajectoryDef
            {
                Guidance = None, 
                TargetLossDegree = 80f, 
                MaxLifeTime = 1200, 
                AccelPerSec = 120f, 
                DesiredSpeed = 600, 
                MaxTrajectory = 1000f, 
                TotalAcceleration = 1234.5,
            },
            AmmoGraphics = new GraphicDef
            {
                ModelName = "", 
                VisualProbability = 1f,
                ShieldHitDraw = false,
                Particles = new AmmoParticleDef
                {
                    Hit = new ParticleDef
                    {
                    },
                },
                Lines = new LineDef
                {
                    ColorVariance = Random(start: 0.75f, end: 2f),
                    WidthVariance = Random(start: 0f, end: 0f), 
                    Tracer = new TracerBaseDef
                    {
                        Enable = true,
                        Length = 5f, //
                        Width = 0.1f, //
                        Color = Color(red: 3, green: 2, blue: 1f, alpha: 1), 
                        VisualFadeStart = 0, 
                        VisualFadeEnd = 0, 
                        Textures = new[] {
                            "WeaponLaser", 
                        },
                        TextureMode = Normal, 
                    },
                    Trail = new TrailDef
                    {
                        Enable = true,
                        Textures = new[] {
                            "WeaponLaser", 
                        },
                        TextureMode = Normal,
                        DecayTime = 3, 
                        Color = Color(red: 0, green: 0, blue: 1, alpha: 1),
                        Back = false,
                        CustomWidth = 0,
                        UseWidthVariance = false,
                        UseColorFade = true,
                    },
                },
            },
            AmmoAudio = new AmmoAudioDef
            {
                HitPlayChance = 0.5f,
                HitPlayShield = true,
            },
        };
    }
}

