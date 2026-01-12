using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x0200013E RID: 318
	[StructLayout(2)]
	public struct AnimationScriptPlayable
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167567, XrefRangeEnd = 1167576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationScriptPlayable(PlayableHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationScriptPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0000C730 File Offset: 0x0000A930
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationScriptPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0000C774 File Offset: 0x0000A974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167576, XrefRangeEnd = 1167583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AnimationScriptPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationScriptPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationScriptPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationScriptPlayable()
		{
			Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationScriptPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr);
			AnimationScriptPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, "m_Handle");
			AnimationScriptPlayable.NativeFieldInfoPtr_m_NullPlayable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, "m_NullPlayable");
			AnimationScriptPlayable.NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, 100663442);
			AnimationScriptPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, 100663443);
			AnimationScriptPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationScriptPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, 100663444);
			AnimationScriptPlayable.CreateHandleInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationScriptPlayable.CreateHandleInternal_InjectedDelegate>("UnityEngine.Animations.AnimationScriptPlayable::CreateHandleInternal_Injected");
			AnimationScriptPlayable.SetProcessInputsInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationScriptPlayable.SetProcessInputsInternal_InjectedDelegate>("UnityEngine.Animations.AnimationScriptPlayable::SetProcessInputsInternal_Injected");
			AnimationScriptPlayable.GetProcessInputsInternal_InjectedDelegateField = IL2CPP.ResolveICall<AnimationScriptPlayable.GetProcessInputsInternal_InjectedDelegate>("UnityEngine.Animations.AnimationScriptPlayable::GetProcessInputsInternal_Injected");
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0000C889 File Offset: 0x0000AA89
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationScriptPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000C89C File Offset: 0x0000AA9C
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0000C8BA File Offset: 0x0000AABA
		public unsafe static AnimationScriptPlayable m_NullPlayable
		{
			get
			{
				AnimationScriptPlayable animationScriptPlayable;
				IL2CPP.il2cpp_field_static_get_value(AnimationScriptPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&animationScriptPlayable));
				return animationScriptPlayable;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationScriptPlayable.NativeFieldInfoPtr_m_NullPlayable, (void*)(&value));
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000C8CC File Offset: 0x0000AACC
		public static AnimationScriptPlayable Null
		{
			get
			{
				return AnimationScriptPlayable.m_NullPlayable;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public static PlayableHandle CreateHandle<T>(PlayableGraph graph, int inputCount) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public void CheckJobTypeValidity<T>()
		{
			Type jobType = this.GetHandle().GetJobType();
			bool flag = jobType != Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>());
			if (flag)
			{
				throw new ArgumentException(string.Format("Wrong type: the given job type ({0}) is different from the creation job type ({1}).", Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()).FullName, jobType.FullName));
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0000C93C File Offset: 0x0000AB3C
		public static implicit operator Playable(AnimationScriptPlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0000C95C File Offset: 0x0000AB5C
		public static explicit operator AnimationScriptPlayable(Playable playable)
		{
			return new AnimationScriptPlayable(playable.GetHandle());
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0000C97A File Offset: 0x0000AB7A
		public void SetProcessInputs(bool value)
		{
			AnimationScriptPlayable.SetProcessInputsInternal(this.GetHandle(), value);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0000C98C File Offset: 0x0000AB8C
		public bool GetProcessInputs()
		{
			return AnimationScriptPlayable.GetProcessInputsInternal(this.GetHandle());
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0000C9A9 File Offset: 0x0000ABA9
		public static bool CreateHandleInternal(PlayableGraph graph, ref PlayableHandle handle, IntPtr jobReflectionData)
		{
			return AnimationScriptPlayable.CreateHandleInternal_Injected(ref graph, ref handle, jobReflectionData);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000C9B4 File Offset: 0x0000ABB4
		public static void SetProcessInputsInternal(PlayableHandle handle, bool value)
		{
			AnimationScriptPlayable.SetProcessInputsInternal_Injected(ref handle, value);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000C9BE File Offset: 0x0000ABBE
		public static bool GetProcessInputsInternal(PlayableHandle handle)
		{
			return AnimationScriptPlayable.GetProcessInputsInternal_Injected(ref handle);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000C9C7 File Offset: 0x0000ABC7
		public static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref PlayableHandle handle, IntPtr jobReflectionData)
		{
			return AnimationScriptPlayable.CreateHandleInternal_InjectedDelegateField(ref graph, ref handle, jobReflectionData);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000C9DF File Offset: 0x0000ABDF
		public static void SetProcessInputsInternal_Injected(ref PlayableHandle handle, bool value)
		{
			AnimationScriptPlayable.SetProcessInputsInternal_InjectedDelegateField(ref handle, value);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000C9F3 File Offset: 0x0000ABF3
		public static bool GetProcessInputsInternal_Injected(ref PlayableHandle handle)
		{
			return AnimationScriptPlayable.GetProcessInputsInternal_InjectedDelegateField(ref handle);
		}

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_m_NullPlayable;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableHandle_0;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AnimationScriptPlayable_0;

		// Token: 0x0400022C RID: 556
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x0400022D RID: 557
		private static readonly AnimationScriptPlayable.CreateHandleInternal_InjectedDelegate CreateHandleInternal_InjectedDelegateField;

		// Token: 0x0400022E RID: 558
		private static readonly AnimationScriptPlayable.SetProcessInputsInternal_InjectedDelegate SetProcessInputsInternal_InjectedDelegateField;

		// Token: 0x0400022F RID: 559
		private static readonly AnimationScriptPlayable.GetProcessInputsInternal_InjectedDelegate GetProcessInputsInternal_InjectedDelegateField;

		// Token: 0x0200013F RID: 319
		// (Invoke) Token: 0x060005EC RID: 1516
		private delegate bool CreateHandleInternal_InjectedDelegate(IntPtr graph, IntPtr handle, IntPtr jobReflectionData);

		// Token: 0x02000140 RID: 320
		// (Invoke) Token: 0x060005EE RID: 1518
		private delegate void SetProcessInputsInternal_InjectedDelegate(IntPtr handle, bool value);

		// Token: 0x02000141 RID: 321
		// (Invoke) Token: 0x060005F0 RID: 1520
		private delegate bool GetProcessInputsInternal_InjectedDelegate(IntPtr handle);
	}
}
