using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Animations
{
	// Token: 0x02000133 RID: 307
	[StructLayout(2)]
	public struct AnimationPlayableOutput
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x0000BABC File Offset: 0x00009CBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167433, RefRangeEnd = 1167434, XrefRangeStart = 1167406, XrefRangeEnd = 1167433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationPlayableOutput Create(PlayableGraph graph, string name, Animator target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_Create_Public_Static_AnimationPlayableOutput_PlayableGraph_String_Animator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0000BB40 File Offset: 0x00009D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167434, XrefRangeEnd = 1167443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationPlayableOutput(PlayableOutputHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0000BB88 File Offset: 0x00009D88
		public unsafe static AnimationPlayableOutput Null
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167443, XrefRangeEnd = 1167456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_get_Null_Public_Static_get_AnimationPlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000BBCC File Offset: 0x00009DCC
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableOutputHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0000BC10 File Offset: 0x00009E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1166961, RefRangeEnd = 1166962, XrefRangeStart = 1166961, XrefRangeEnd = 1166962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator PlayableOutput(AnimationPlayableOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_AnimationPlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0000BC64 File Offset: 0x00009E64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1167469, RefRangeEnd = 1167470, XrefRangeStart = 1167456, XrefRangeEnd = 1167469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator AnimationPlayableOutput(PlayableOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_op_Explicit_Public_Static_AnimationPlayableOutput_PlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1167470, XrefRangeEnd = 1167472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTarget(Animator value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_SetTarget_Public_Void_Animator_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000BD04 File Offset: 0x00009F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalSetTarget(ref PlayableOutputHandle handle, Animator target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationPlayableOutput.NativeMethodInfoPtr_InternalSetTarget_Private_Static_Void_byref_PlayableOutputHandle_Animator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0000BD64 File Offset: 0x00009F64
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationPlayableOutput()
		{
			Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "AnimationPlayableOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr);
			AnimationPlayableOutput.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, "m_Handle");
			AnimationPlayableOutput.NativeMethodInfoPtr_Create_Public_Static_AnimationPlayableOutput_PlayableGraph_String_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663421);
			AnimationPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663422);
			AnimationPlayableOutput.NativeMethodInfoPtr_get_Null_Public_Static_get_AnimationPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663423);
			AnimationPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663424);
			AnimationPlayableOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_AnimationPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663425);
			AnimationPlayableOutput.NativeMethodInfoPtr_op_Explicit_Public_Static_AnimationPlayableOutput_PlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663426);
			AnimationPlayableOutput.NativeMethodInfoPtr_SetTarget_Public_Void_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663427);
			AnimationPlayableOutput.NativeMethodInfoPtr_InternalSetTarget_Private_Static_Void_byref_PlayableOutputHandle_Animator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, 100663428);
			AnimationPlayableOutput.InternalGetTargetDelegateField = IL2CPP.ResolveICall<AnimationPlayableOutput.InternalGetTargetDelegate>("UnityEngine.Animations.AnimationPlayableOutput::InternalGetTarget");
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0000BE57 File Offset: 0x0000A057
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationPlayableOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0000BE6C File Offset: 0x0000A06C
		public Animator GetTarget()
		{
			return AnimationPlayableOutput.InternalGetTarget(ref this.m_Handle);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0000BE8C File Offset: 0x0000A08C
		public static Animator InternalGetTarget(ref PlayableOutputHandle handle)
		{
			IntPtr intPtr = AnimationPlayableOutput.InternalGetTargetDelegateField(ref handle);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
		}

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AnimationPlayableOutput_PlayableGraph_String_Animator_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_get_Null_Public_Static_get_AnimationPlayableOutput_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_AnimationPlayableOutput_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_AnimationPlayableOutput_PlayableOutput_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_SetTarget_Public_Void_Animator_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetTarget_Private_Static_Void_byref_PlayableOutputHandle_Animator_0;

		// Token: 0x0400020D RID: 525
		[FieldOffset(0)]
		public PlayableOutputHandle m_Handle;

		// Token: 0x0400020E RID: 526
		private static readonly AnimationPlayableOutput.InternalGetTargetDelegate InternalGetTargetDelegateField;

		// Token: 0x02000134 RID: 308
		// (Invoke) Token: 0x060005A0 RID: 1440
		private delegate IntPtr InternalGetTargetDelegate(IntPtr handle);
	}
}
