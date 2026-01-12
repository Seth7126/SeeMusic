using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200001F RID: 31
	public sealed class AnimationClip : Motion
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000034F0 File Offset: 0x000016F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1165276, RefRangeEnd = 1165277, XrefRangeStart = 1165270, XrefRangeEnd = 1165276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationClip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000353C File Offset: 0x0000173C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165277, XrefRangeEnd = 1165279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_CreateAnimationClip(AnimationClip self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_Internal_CreateAnimationClip_Private_Static_Void_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003588 File Offset: 0x00001788
		public unsafe float length
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1165281, RefRangeEnd = 1165284, XrefRangeStart = 1165279, XrefRangeEnd = 1165281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_length_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000035D8 File Offset: 0x000017D8
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00003628 File Offset: 0x00001828
		public unsafe float frameRate
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1165286, RefRangeEnd = 1165290, XrefRangeStart = 1165284, XrefRangeEnd = 1165286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_frameRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165292, RefRangeEnd = 1165293, XrefRangeStart = 1165290, XrefRangeEnd = 1165292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000367C File Offset: 0x0000187C
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000036CC File Offset: 0x000018CC
		public new unsafe bool legacy
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1165295, RefRangeEnd = 1165297, XrefRangeStart = 1165293, XrefRangeEnd = 1165295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_legacy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165299, RefRangeEnd = 1165300, XrefRangeStart = 1165297, XrefRangeEnd = 1165299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_set_legacy_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003720 File Offset: 0x00001920
		public unsafe bool empty
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1165302, RefRangeEnd = 1165307, XrefRangeStart = 1165300, XrefRangeEnd = 1165302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_empty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003770 File Offset: 0x00001970
		public unsafe bool hasGenericRootTransform
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165309, RefRangeEnd = 1165310, XrefRangeStart = 1165307, XrefRangeEnd = 1165309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_hasGenericRootTransform_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000037C0 File Offset: 0x000019C0
		public unsafe bool hasMotionCurves
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165312, RefRangeEnd = 1165313, XrefRangeStart = 1165310, XrefRangeEnd = 1165312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_hasMotionCurves_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003810 File Offset: 0x00001A10
		public unsafe bool hasRootCurves
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165315, RefRangeEnd = 1165316, XrefRangeStart = 1165313, XrefRangeEnd = 1165315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_hasRootCurves_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00003860 File Offset: 0x00001A60
		public unsafe bool hasRootMotion
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1165318, RefRangeEnd = 1165319, XrefRangeStart = 1165316, XrefRangeEnd = 1165318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationClip.NativeMethodInfoPtr_get_hasRootMotion_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000038B0 File Offset: 0x00001AB0
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationClip()
		{
			Il2CppClassPointerStore<AnimationClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "AnimationClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr);
			AnimationClip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663313);
			AnimationClip.NativeMethodInfoPtr_Internal_CreateAnimationClip_Private_Static_Void_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663314);
			AnimationClip.NativeMethodInfoPtr_get_length_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663315);
			AnimationClip.NativeMethodInfoPtr_get_frameRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663316);
			AnimationClip.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663317);
			AnimationClip.NativeMethodInfoPtr_get_legacy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663318);
			AnimationClip.NativeMethodInfoPtr_set_legacy_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663319);
			AnimationClip.NativeMethodInfoPtr_get_empty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663320);
			AnimationClip.NativeMethodInfoPtr_get_hasGenericRootTransform_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663321);
			AnimationClip.NativeMethodInfoPtr_get_hasMotionCurves_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663322);
			AnimationClip.NativeMethodInfoPtr_get_hasRootCurves_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663323);
			AnimationClip.NativeMethodInfoPtr_get_hasRootMotion_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationClip>.NativeClassPtr, 100663324);
			AnimationClip.SampleAnimationDelegateField = IL2CPP.ResolveICall<AnimationClip.SampleAnimationDelegate>("UnityEngine.AnimationClip::SampleAnimation");
			AnimationClip.get_startTimeDelegateField = IL2CPP.ResolveICall<AnimationClip.get_startTimeDelegate>("UnityEngine.AnimationClip::get_startTime");
			AnimationClip.get_stopTimeDelegateField = IL2CPP.ResolveICall<AnimationClip.get_stopTimeDelegate>("UnityEngine.AnimationClip::get_stopTime");
			AnimationClip.SetCurveDelegateField = IL2CPP.ResolveICall<AnimationClip.SetCurveDelegate>("UnityEngine.AnimationClip::SetCurve");
			AnimationClip.EnsureQuaternionContinuityDelegateField = IL2CPP.ResolveICall<AnimationClip.EnsureQuaternionContinuityDelegate>("UnityEngine.AnimationClip::EnsureQuaternionContinuity");
			AnimationClip.ClearCurvesDelegateField = IL2CPP.ResolveICall<AnimationClip.ClearCurvesDelegate>("UnityEngine.AnimationClip::ClearCurves");
			AnimationClip.get_wrapModeDelegateField = IL2CPP.ResolveICall<AnimationClip.get_wrapModeDelegate>("UnityEngine.AnimationClip::get_wrapMode");
			AnimationClip.set_wrapModeDelegateField = IL2CPP.ResolveICall<AnimationClip.set_wrapModeDelegate>("UnityEngine.AnimationClip::set_wrapMode");
			AnimationClip.get_humanMotionDelegateField = IL2CPP.ResolveICall<AnimationClip.get_humanMotionDelegate>("UnityEngine.AnimationClip::get_humanMotion");
			AnimationClip.get_hasMotionFloatCurvesDelegateField = IL2CPP.ResolveICall<AnimationClip.get_hasMotionFloatCurvesDelegate>("UnityEngine.AnimationClip::get_hasMotionFloatCurves");
			AnimationClip.AddEventInternalDelegateField = IL2CPP.ResolveICall<AnimationClip.AddEventInternalDelegate>("UnityEngine.AnimationClip::AddEventInternal");
			AnimationClip.SetEventsInternalDelegateField = IL2CPP.ResolveICall<AnimationClip.SetEventsInternalDelegate>("UnityEngine.AnimationClip::SetEventsInternal");
			AnimationClip.GetEventsInternalDelegateField = IL2CPP.ResolveICall<AnimationClip.GetEventsInternalDelegate>("UnityEngine.AnimationClip::GetEventsInternal");
			AnimationClip.get_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<AnimationClip.get_localBounds_InjectedDelegate>("UnityEngine.AnimationClip::get_localBounds_Injected");
			AnimationClip.set_localBounds_InjectedDelegateField = IL2CPP.ResolveICall<AnimationClip.set_localBounds_InjectedDelegate>("UnityEngine.AnimationClip::set_localBounds_Injected");
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003AB1 File Offset: 0x00001CB1
		public AnimationClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003ABA File Offset: 0x00001CBA
		public void SampleAnimation(GameObject go, float time)
		{
			AnimationClip.SampleAnimation(go, this, time, this.wrapMode);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003ACC File Offset: 0x00001CCC
		public static void SampleAnimation(GameObject go, AnimationClip clip, float inTime, WrapMode wrapMode)
		{
			AnimationClip.SampleAnimationDelegateField(IL2CPP.Il2CppObjectBaseToPtr(go), IL2CPP.Il2CppObjectBaseToPtr(clip), inTime, wrapMode);
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003AF2 File Offset: 0x00001CF2
		public float startTime
		{
			get
			{
				return AnimationClip.get_startTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003B04 File Offset: 0x00001D04
		public float stopTime
		{
			get
			{
				return AnimationClip.get_stopTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003B16 File Offset: 0x00001D16
		public void SetCurve(string relativePath, Type type, string propertyName, AnimationCurve curve)
		{
			AnimationClip.SetCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(relativePath), IL2CPP.Il2CppObjectBaseToPtr(type), IL2CPP.ManagedStringToIl2Cpp(propertyName), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003B4C File Offset: 0x00001D4C
		public void EnsureQuaternionContinuity()
		{
			AnimationClip.EnsureQuaternionContinuityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003B5E File Offset: 0x00001D5E
		public void ClearCurves()
		{
			AnimationClip.ClearCurvesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003B70 File Offset: 0x00001D70
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00003B82 File Offset: 0x00001D82
		public WrapMode wrapMode
		{
			get
			{
				return AnimationClip.get_wrapModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AnimationClip.set_wrapModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003B98 File Offset: 0x00001D98
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00003BAE File Offset: 0x00001DAE
		public Bounds localBounds
		{
			get
			{
				Bounds bounds;
				this.get_localBounds_Injected(out bounds);
				return bounds;
			}
			set
			{
				this.set_localBounds_Injected(ref value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003BB8 File Offset: 0x00001DB8
		public bool humanMotion
		{
			get
			{
				return AnimationClip.get_humanMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00003BCA File Offset: 0x00001DCA
		public bool hasMotionFloatCurves
		{
			get
			{
				return AnimationClip.get_hasMotionFloatCurvesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003BDC File Offset: 0x00001DDC
		public void AddEvent(AnimationEvent evt)
		{
			bool flag = evt == null;
			if (flag)
			{
				throw new ArgumentNullException("evt");
			}
			this.AddEventInternal(evt);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003C05 File Offset: 0x00001E05
		public void AddEventInternal(Object evt)
		{
			AnimationClip.AddEventInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(evt));
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003C20 File Offset: 0x00001E20
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003C3D File Offset: 0x00001E3D
		public Il2CppReferenceArray<AnimationEvent> events
		{
			get
			{
				return this.GetEventsInternal().Cast<Il2CppReferenceArray<AnimationEvent>>();
			}
			set
			{
				this.SetEventsInternal(value);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00003C48 File Offset: 0x00001E48
		public void SetEventsInternal(Array value)
		{
			AnimationClip.SetEventsInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00003C64 File Offset: 0x00001E64
		public Array GetEventsInternal()
		{
			IntPtr intPtr = AnimationClip.GetEventsInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003C99 File Offset: 0x00001E99
		public void get_localBounds_Injected(out Bounds ret)
		{
			AnimationClip.get_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003CAF File Offset: 0x00001EAF
		public void set_localBounds_Injected(ref Bounds value)
		{
			AnimationClip.set_localBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CreateAnimationClip_Private_Static_Void_AnimationClip_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_get_Single_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_get_frameRate_Public_get_Single_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_set_frameRate_Public_set_Void_Single_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_get_legacy_Public_get_Boolean_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_set_legacy_Public_set_Void_Boolean_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_get_empty_Public_get_Boolean_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_get_hasGenericRootTransform_Public_get_Boolean_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_get_hasMotionCurves_Public_get_Boolean_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_hasRootCurves_Public_get_Boolean_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_get_hasRootMotion_Internal_get_Boolean_0;

		// Token: 0x04000044 RID: 68
		private static readonly AnimationClip.SampleAnimationDelegate SampleAnimationDelegateField;

		// Token: 0x04000045 RID: 69
		private static readonly AnimationClip.get_startTimeDelegate get_startTimeDelegateField;

		// Token: 0x04000046 RID: 70
		private static readonly AnimationClip.get_stopTimeDelegate get_stopTimeDelegateField;

		// Token: 0x04000047 RID: 71
		private static readonly AnimationClip.SetCurveDelegate SetCurveDelegateField;

		// Token: 0x04000048 RID: 72
		private static readonly AnimationClip.EnsureQuaternionContinuityDelegate EnsureQuaternionContinuityDelegateField;

		// Token: 0x04000049 RID: 73
		private static readonly AnimationClip.ClearCurvesDelegate ClearCurvesDelegateField;

		// Token: 0x0400004A RID: 74
		private static readonly AnimationClip.get_wrapModeDelegate get_wrapModeDelegateField;

		// Token: 0x0400004B RID: 75
		private static readonly AnimationClip.set_wrapModeDelegate set_wrapModeDelegateField;

		// Token: 0x0400004C RID: 76
		private static readonly AnimationClip.get_humanMotionDelegate get_humanMotionDelegateField;

		// Token: 0x0400004D RID: 77
		private static readonly AnimationClip.get_hasMotionFloatCurvesDelegate get_hasMotionFloatCurvesDelegateField;

		// Token: 0x0400004E RID: 78
		private static readonly AnimationClip.AddEventInternalDelegate AddEventInternalDelegateField;

		// Token: 0x0400004F RID: 79
		private static readonly AnimationClip.SetEventsInternalDelegate SetEventsInternalDelegateField;

		// Token: 0x04000050 RID: 80
		private static readonly AnimationClip.GetEventsInternalDelegate GetEventsInternalDelegateField;

		// Token: 0x04000051 RID: 81
		private static readonly AnimationClip.get_localBounds_InjectedDelegate get_localBounds_InjectedDelegateField;

		// Token: 0x04000052 RID: 82
		private static readonly AnimationClip.set_localBounds_InjectedDelegate set_localBounds_InjectedDelegateField;

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000B2 RID: 178
		private delegate void SampleAnimationDelegate(IntPtr go, IntPtr clip, float inTime, WrapMode wrapMode);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000B4 RID: 180
		private delegate float get_startTimeDelegate(IntPtr @this);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000B6 RID: 182
		private delegate float get_stopTimeDelegate(IntPtr @this);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000B8 RID: 184
		private delegate void SetCurveDelegate(IntPtr @this, IntPtr relativePath, IntPtr type, IntPtr propertyName, IntPtr curve);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000BA RID: 186
		private delegate void EnsureQuaternionContinuityDelegate(IntPtr @this);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000BC RID: 188
		private delegate void ClearCurvesDelegate(IntPtr @this);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000BE RID: 190
		private delegate WrapMode get_wrapModeDelegate(IntPtr @this);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000C0 RID: 192
		private delegate void set_wrapModeDelegate(IntPtr @this, WrapMode value);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate bool get_humanMotionDelegate(IntPtr @this);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000C4 RID: 196
		private delegate bool get_hasMotionFloatCurvesDelegate(IntPtr @this);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000C6 RID: 198
		private delegate void AddEventInternalDelegate(IntPtr @this, IntPtr evt);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000C8 RID: 200
		private delegate void SetEventsInternalDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000CA RID: 202
		private delegate IntPtr GetEventsInternalDelegate(IntPtr @this);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000CC RID: 204
		private delegate void get_localBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000CE RID: 206
		private delegate void set_localBounds_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
