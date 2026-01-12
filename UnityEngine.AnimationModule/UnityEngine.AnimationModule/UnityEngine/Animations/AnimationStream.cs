using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x02000142 RID: 322
	[StructLayout(2)]
	public struct AnimationStream
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x0000CA04 File Offset: 0x0000AC04
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationStream()
		{
			Il2CppClassPointerStore<AnimationStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr);
			AnimationStream.NativeFieldInfoPtr_m_AnimatorBindingsVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "m_AnimatorBindingsVersion");
			AnimationStream.NativeFieldInfoPtr_constant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "constant");
			AnimationStream.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "input");
			AnimationStream.NativeFieldInfoPtr_output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "output");
			AnimationStream.NativeFieldInfoPtr_workspace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "workspace");
			AnimationStream.NativeFieldInfoPtr_inputStreamAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "inputStreamAccessor");
			AnimationStream.NativeFieldInfoPtr_animationHandleBinder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, "animationHandleBinder");
			AnimationStream.CopyAnimationStreamMotionInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.CopyAnimationStreamMotionInternal_InjectedDelegate>("UnityEngine.Animations.AnimationStream::CopyAnimationStreamMotionInternal_Injected");
			AnimationStream.GetDeltaTime_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetDeltaTime_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetDeltaTime_Injected");
			AnimationStream.GetIsHumanStream_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetIsHumanStream_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetIsHumanStream_Injected");
			AnimationStream.GetVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetVelocity_Injected");
			AnimationStream.SetVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.SetVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationStream::SetVelocity_Injected");
			AnimationStream.GetAngularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetAngularVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetAngularVelocity_Injected");
			AnimationStream.SetAngularVelocity_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.SetAngularVelocity_InjectedDelegate>("UnityEngine.Animations.AnimationStream::SetAngularVelocity_Injected");
			AnimationStream.GetRootMotionPosition_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetRootMotionPosition_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetRootMotionPosition_Injected");
			AnimationStream.GetRootMotionRotation_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetRootMotionRotation_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetRootMotionRotation_Injected");
			AnimationStream.GetInputStreamCount_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetInputStreamCount_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetInputStreamCount_Injected");
			AnimationStream.InternalGetInputStream_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.InternalGetInputStream_InjectedDelegate>("UnityEngine.Animations.AnimationStream::InternalGetInputStream_Injected");
			AnimationStream.InternalGetInputWeight_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.InternalGetInputWeight_InjectedDelegate>("UnityEngine.Animations.AnimationStream::InternalGetInputWeight_Injected");
			AnimationStream.GetHumanStream_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.GetHumanStream_InjectedDelegate>("UnityEngine.Animations.AnimationStream::GetHumanStream_Injected");
			AnimationStream.InternalReadSceneTransforms_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.InternalReadSceneTransforms_InjectedDelegate>("UnityEngine.Animations.AnimationStream::InternalReadSceneTransforms_Injected");
			AnimationStream.InternalWriteSceneTransforms_InjectedDelegateField = IL2CPP.ResolveICall<AnimationStream.InternalWriteSceneTransforms_InjectedDelegate>("UnityEngine.Animations.AnimationStream::InternalWriteSceneTransforms_Injected");
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000CBA1 File Offset: 0x0000ADA1
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationStream>.NativeClassPtr, ref this));
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public uint animatorBindingsVersion
		{
			get
			{
				return this.m_AnimatorBindingsVersion;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		public bool isValid
		{
			get
			{
				return this.m_AnimatorBindingsVersion >= 2U && this.constant != IntPtr.Zero && this.input != IntPtr.Zero && this.output != IntPtr.Zero && this.workspace != IntPtr.Zero && this.animationHandleBinder != IntPtr.Zero;
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000CC44 File Offset: 0x0000AE44
		public void CheckIsValid()
		{
			bool flag = !this.isValid;
			if (flag)
			{
				throw new InvalidOperationException("The AnimationStream is invalid.");
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000CC6C File Offset: 0x0000AE6C
		public float deltaTime
		{
			get
			{
				this.CheckIsValid();
				return this.GetDeltaTime();
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0000CC8C File Offset: 0x0000AE8C
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0000CCAB File Offset: 0x0000AEAB
		public Vector3 velocity
		{
			get
			{
				this.CheckIsValid();
				return this.GetVelocity();
			}
			set
			{
				this.CheckIsValid();
				this.SetVelocity(value);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000CCC0 File Offset: 0x0000AEC0
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000CCDF File Offset: 0x0000AEDF
		public Vector3 angularVelocity
		{
			get
			{
				this.CheckIsValid();
				return this.GetAngularVelocity();
			}
			set
			{
				this.CheckIsValid();
				this.SetAngularVelocity(value);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		public Vector3 rootMotionPosition
		{
			get
			{
				this.CheckIsValid();
				return this.GetRootMotionPosition();
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0000CD14 File Offset: 0x0000AF14
		public Quaternion rootMotionRotation
		{
			get
			{
				this.CheckIsValid();
				return this.GetRootMotionRotation();
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0000CD34 File Offset: 0x0000AF34
		public bool isHumanStream
		{
			get
			{
				this.CheckIsValid();
				return this.GetIsHumanStream();
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000CD54 File Offset: 0x0000AF54
		public AnimationHumanStream AsHuman()
		{
			this.CheckIsValid();
			bool flag = !this.GetIsHumanStream();
			if (flag)
			{
				throw new InvalidOperationException("Cannot create an AnimationHumanStream for a generic rig.");
			}
			return this.GetHumanStream();
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0000CD8C File Offset: 0x0000AF8C
		public int inputStreamCount
		{
			get
			{
				this.CheckIsValid();
				return this.GetInputStreamCount();
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0000CDAC File Offset: 0x0000AFAC
		public AnimationStream GetInputStream(int index)
		{
			this.CheckIsValid();
			return this.InternalGetInputStream(index);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		public float GetInputWeight(int index)
		{
			this.CheckIsValid();
			return this.InternalGetInputWeight(index);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000CDEC File Offset: 0x0000AFEC
		public void CopyAnimationStreamMotion(AnimationStream animationStream)
		{
			this.CheckIsValid();
			animationStream.CheckIsValid();
			this.CopyAnimationStreamMotionInternal(animationStream);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000CE06 File Offset: 0x0000B006
		public void ReadSceneTransforms()
		{
			this.CheckIsValid();
			this.InternalReadSceneTransforms();
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000CE17 File Offset: 0x0000B017
		public void WriteSceneTransforms()
		{
			this.CheckIsValid();
			this.InternalWriteSceneTransforms();
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000CE28 File Offset: 0x0000B028
		public void CopyAnimationStreamMotionInternal(AnimationStream animationStream)
		{
			AnimationStream.CopyAnimationStreamMotionInternal_Injected(ref this, ref animationStream);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0000CE32 File Offset: 0x0000B032
		public float GetDeltaTime()
		{
			return AnimationStream.GetDeltaTime_Injected(ref this);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0000CE3A File Offset: 0x0000B03A
		public bool GetIsHumanStream()
		{
			return AnimationStream.GetIsHumanStream_Injected(ref this);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0000CE44 File Offset: 0x0000B044
		public Vector3 GetVelocity()
		{
			Vector3 vector;
			AnimationStream.GetVelocity_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000CE5A File Offset: 0x0000B05A
		public void SetVelocity(Vector3 velocity)
		{
			AnimationStream.SetVelocity_Injected(ref this, ref velocity);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0000CE64 File Offset: 0x0000B064
		public Vector3 GetAngularVelocity()
		{
			Vector3 vector;
			AnimationStream.GetAngularVelocity_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0000CE7A File Offset: 0x0000B07A
		public void SetAngularVelocity(Vector3 velocity)
		{
			AnimationStream.SetAngularVelocity_Injected(ref this, ref velocity);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0000CE84 File Offset: 0x0000B084
		public Vector3 GetRootMotionPosition()
		{
			Vector3 vector;
			AnimationStream.GetRootMotionPosition_Injected(ref this, out vector);
			return vector;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0000CE9C File Offset: 0x0000B09C
		public Quaternion GetRootMotionRotation()
		{
			Quaternion quaternion;
			AnimationStream.GetRootMotionRotation_Injected(ref this, out quaternion);
			return quaternion;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0000CEB2 File Offset: 0x0000B0B2
		public int GetInputStreamCount()
		{
			return AnimationStream.GetInputStreamCount_Injected(ref this);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public AnimationStream InternalGetInputStream(int index)
		{
			AnimationStream animationStream;
			AnimationStream.InternalGetInputStream_Injected(ref this, index, out animationStream);
			return animationStream;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0000CED3 File Offset: 0x0000B0D3
		public float InternalGetInputWeight(int index)
		{
			return AnimationStream.InternalGetInputWeight_Injected(ref this, index);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0000CEDC File Offset: 0x0000B0DC
		public AnimationHumanStream GetHumanStream()
		{
			AnimationHumanStream animationHumanStream;
			AnimationStream.GetHumanStream_Injected(ref this, out animationHumanStream);
			return animationHumanStream;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0000CEF2 File Offset: 0x0000B0F2
		public void InternalReadSceneTransforms()
		{
			AnimationStream.InternalReadSceneTransforms_Injected(ref this);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0000CEFA File Offset: 0x0000B0FA
		public void InternalWriteSceneTransforms()
		{
			AnimationStream.InternalWriteSceneTransforms_Injected(ref this);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0000CF02 File Offset: 0x0000B102
		public static void CopyAnimationStreamMotionInternal_Injected(ref AnimationStream _unity_self, ref AnimationStream animationStream)
		{
			AnimationStream.CopyAnimationStreamMotionInternal_InjectedDelegateField(ref _unity_self, ref animationStream);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000CF16 File Offset: 0x0000B116
		public static float GetDeltaTime_Injected(ref AnimationStream _unity_self)
		{
			return AnimationStream.GetDeltaTime_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0000CF26 File Offset: 0x0000B126
		public static bool GetIsHumanStream_Injected(ref AnimationStream _unity_self)
		{
			return AnimationStream.GetIsHumanStream_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0000CF36 File Offset: 0x0000B136
		public static void GetVelocity_Injected(ref AnimationStream _unity_self, out Vector3 ret)
		{
			AnimationStream.GetVelocity_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0000CF4A File Offset: 0x0000B14A
		public static void SetVelocity_Injected(ref AnimationStream _unity_self, ref Vector3 velocity)
		{
			AnimationStream.SetVelocity_InjectedDelegateField(ref _unity_self, ref velocity);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0000CF5E File Offset: 0x0000B15E
		public static void GetAngularVelocity_Injected(ref AnimationStream _unity_self, out Vector3 ret)
		{
			AnimationStream.GetAngularVelocity_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0000CF72 File Offset: 0x0000B172
		public static void SetAngularVelocity_Injected(ref AnimationStream _unity_self, ref Vector3 velocity)
		{
			AnimationStream.SetAngularVelocity_InjectedDelegateField(ref _unity_self, ref velocity);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0000CF86 File Offset: 0x0000B186
		public static void GetRootMotionPosition_Injected(ref AnimationStream _unity_self, out Vector3 ret)
		{
			AnimationStream.GetRootMotionPosition_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0000CF9A File Offset: 0x0000B19A
		public static void GetRootMotionRotation_Injected(ref AnimationStream _unity_self, out Quaternion ret)
		{
			AnimationStream.GetRootMotionRotation_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0000CFAE File Offset: 0x0000B1AE
		public static int GetInputStreamCount_Injected(ref AnimationStream _unity_self)
		{
			return AnimationStream.GetInputStreamCount_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000CFBE File Offset: 0x0000B1BE
		public static void InternalGetInputStream_Injected(ref AnimationStream _unity_self, int index, out AnimationStream ret)
		{
			AnimationStream.InternalGetInputStream_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000CFD6 File Offset: 0x0000B1D6
		public static float InternalGetInputWeight_Injected(ref AnimationStream _unity_self, int index)
		{
			return AnimationStream.InternalGetInputWeight_InjectedDelegateField(ref _unity_self, index);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0000CFEA File Offset: 0x0000B1EA
		public static void GetHumanStream_Injected(ref AnimationStream _unity_self, out AnimationHumanStream ret)
		{
			AnimationStream.GetHumanStream_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0000CFFE File Offset: 0x0000B1FE
		public static void InternalReadSceneTransforms_Injected(ref AnimationStream _unity_self)
		{
			AnimationStream.InternalReadSceneTransforms_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0000D00E File Offset: 0x0000B20E
		public static void InternalWriteSceneTransforms_Injected(ref AnimationStream _unity_self)
		{
			AnimationStream.InternalWriteSceneTransforms_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimatorBindingsVersion;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_constant;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeFieldInfoPtr_output;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeFieldInfoPtr_workspace;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeFieldInfoPtr_inputStreamAccessor;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_animationHandleBinder;

		// Token: 0x04000237 RID: 567
		[FieldOffset(0)]
		public uint m_AnimatorBindingsVersion;

		// Token: 0x04000238 RID: 568
		[FieldOffset(8)]
		public IntPtr constant;

		// Token: 0x04000239 RID: 569
		[FieldOffset(16)]
		public IntPtr input;

		// Token: 0x0400023A RID: 570
		[FieldOffset(24)]
		public IntPtr output;

		// Token: 0x0400023B RID: 571
		[FieldOffset(32)]
		public IntPtr workspace;

		// Token: 0x0400023C RID: 572
		[FieldOffset(40)]
		public IntPtr inputStreamAccessor;

		// Token: 0x0400023D RID: 573
		[FieldOffset(48)]
		public IntPtr animationHandleBinder;

		// Token: 0x0400023E RID: 574
		public const int InvalidIndex = -1;

		// Token: 0x0400023F RID: 575
		private static readonly AnimationStream.CopyAnimationStreamMotionInternal_InjectedDelegate CopyAnimationStreamMotionInternal_InjectedDelegateField;

		// Token: 0x04000240 RID: 576
		private static readonly AnimationStream.GetDeltaTime_InjectedDelegate GetDeltaTime_InjectedDelegateField;

		// Token: 0x04000241 RID: 577
		private static readonly AnimationStream.GetIsHumanStream_InjectedDelegate GetIsHumanStream_InjectedDelegateField;

		// Token: 0x04000242 RID: 578
		private static readonly AnimationStream.GetVelocity_InjectedDelegate GetVelocity_InjectedDelegateField;

		// Token: 0x04000243 RID: 579
		private static readonly AnimationStream.SetVelocity_InjectedDelegate SetVelocity_InjectedDelegateField;

		// Token: 0x04000244 RID: 580
		private static readonly AnimationStream.GetAngularVelocity_InjectedDelegate GetAngularVelocity_InjectedDelegateField;

		// Token: 0x04000245 RID: 581
		private static readonly AnimationStream.SetAngularVelocity_InjectedDelegate SetAngularVelocity_InjectedDelegateField;

		// Token: 0x04000246 RID: 582
		private static readonly AnimationStream.GetRootMotionPosition_InjectedDelegate GetRootMotionPosition_InjectedDelegateField;

		// Token: 0x04000247 RID: 583
		private static readonly AnimationStream.GetRootMotionRotation_InjectedDelegate GetRootMotionRotation_InjectedDelegateField;

		// Token: 0x04000248 RID: 584
		private static readonly AnimationStream.GetInputStreamCount_InjectedDelegate GetInputStreamCount_InjectedDelegateField;

		// Token: 0x04000249 RID: 585
		private static readonly AnimationStream.InternalGetInputStream_InjectedDelegate InternalGetInputStream_InjectedDelegateField;

		// Token: 0x0400024A RID: 586
		private static readonly AnimationStream.InternalGetInputWeight_InjectedDelegate InternalGetInputWeight_InjectedDelegateField;

		// Token: 0x0400024B RID: 587
		private static readonly AnimationStream.GetHumanStream_InjectedDelegate GetHumanStream_InjectedDelegateField;

		// Token: 0x0400024C RID: 588
		private static readonly AnimationStream.InternalReadSceneTransforms_InjectedDelegate InternalReadSceneTransforms_InjectedDelegateField;

		// Token: 0x0400024D RID: 589
		private static readonly AnimationStream.InternalWriteSceneTransforms_InjectedDelegate InternalWriteSceneTransforms_InjectedDelegateField;

		// Token: 0x02000143 RID: 323
		// (Invoke) Token: 0x06000624 RID: 1572
		private delegate void CopyAnimationStreamMotionInternal_InjectedDelegate(IntPtr _unity_self, IntPtr animationStream);

		// Token: 0x02000144 RID: 324
		// (Invoke) Token: 0x06000626 RID: 1574
		private delegate float GetDeltaTime_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000145 RID: 325
		// (Invoke) Token: 0x06000628 RID: 1576
		private delegate bool GetIsHumanStream_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000146 RID: 326
		// (Invoke) Token: 0x0600062A RID: 1578
		private delegate void GetVelocity_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000147 RID: 327
		// (Invoke) Token: 0x0600062C RID: 1580
		private delegate void SetVelocity_InjectedDelegate(IntPtr _unity_self, IntPtr velocity);

		// Token: 0x02000148 RID: 328
		// (Invoke) Token: 0x0600062E RID: 1582
		private delegate void GetAngularVelocity_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000149 RID: 329
		// (Invoke) Token: 0x06000630 RID: 1584
		private delegate void SetAngularVelocity_InjectedDelegate(IntPtr _unity_self, IntPtr velocity);

		// Token: 0x0200014A RID: 330
		// (Invoke) Token: 0x06000632 RID: 1586
		private delegate void GetRootMotionPosition_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x0200014B RID: 331
		// (Invoke) Token: 0x06000634 RID: 1588
		private delegate void GetRootMotionRotation_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x0200014C RID: 332
		// (Invoke) Token: 0x06000636 RID: 1590
		private delegate int GetInputStreamCount_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200014D RID: 333
		// (Invoke) Token: 0x06000638 RID: 1592
		private delegate void InternalGetInputStream_InjectedDelegate(IntPtr _unity_self, int index, [Out] IntPtr ret);

		// Token: 0x0200014E RID: 334
		// (Invoke) Token: 0x0600063A RID: 1594
		private delegate float InternalGetInputWeight_InjectedDelegate(IntPtr _unity_self, int index);

		// Token: 0x0200014F RID: 335
		// (Invoke) Token: 0x0600063C RID: 1596
		private delegate void GetHumanStream_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000150 RID: 336
		// (Invoke) Token: 0x0600063E RID: 1598
		private delegate void InternalReadSceneTransforms_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000151 RID: 337
		// (Invoke) Token: 0x06000640 RID: 1600
		private delegate void InternalWriteSceneTransforms_InjectedDelegate(IntPtr _unity_self);
	}
}
