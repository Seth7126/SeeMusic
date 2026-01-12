using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000002 RID: 2
	public class AnimationOutputWeightProcessor : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132045, XrefRangeEnd = 1132067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationOutputWeightProcessor(AnimationPlayableOutput output)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOutputWeightProcessor.NativeMethodInfoPtr__ctor_Public_Void_AnimationPlayableOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B0 File Offset: 0x000002B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132067, XrefRangeEnd = 1132078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindMixers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOutputWeightProcessor.NativeMethodInfoPtr_FindMixers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F4 File Offset: 0x000002F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1132106, RefRangeEnd = 1132110, XrefRangeStart = 1132078, XrefRangeEnd = 1132106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindMixers(Playable parent, int port, Playable node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref parent;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref node;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOutputWeightProcessor.NativeMethodInfoPtr_FindMixers_Private_Void_Playable_Int32_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002170 File Offset: 0x00000370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132110, XrefRangeEnd = 1132141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Evaluate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationOutputWeightProcessor.NativeMethodInfoPtr_Evaluate_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021B4 File Offset: 0x000003B4
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationOutputWeightProcessor()
		{
			Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "AnimationOutputWeightProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr);
			AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, "m_Output");
			AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Mixers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, "m_Mixers");
			AnimationOutputWeightProcessor.NativeMethodInfoPtr__ctor_Public_Void_AnimationPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, 100663297);
			AnimationOutputWeightProcessor.NativeMethodInfoPtr_FindMixers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, 100663298);
			AnimationOutputWeightProcessor.NativeMethodInfoPtr_FindMixers_Private_Void_Playable_Int32_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, 100663299);
			AnimationOutputWeightProcessor.NativeMethodInfoPtr_Evaluate_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, 100663300);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000225C File Offset: 0x0000045C
		public AnimationOutputWeightProcessor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002268 File Offset: 0x00000468
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002290 File Offset: 0x00000490
		public unsafe AnimationPlayableOutput m_Output
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Output);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Output)) = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000022B4 File Offset: 0x000004B4
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000022E8 File Offset: 0x000004E8
		public unsafe List<AnimationOutputWeightProcessor.WeightInfo> m_Mixers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Mixers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AnimationOutputWeightProcessor.WeightInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationOutputWeightProcessor.NativeFieldInfoPtr_m_Mixers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_Output;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_Mixers;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AnimationPlayableOutput_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_FindMixers_Private_Void_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_FindMixers_Private_Void_Playable_Int32_Playable_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Public_Virtual_Final_New_Void_0;

		// Token: 0x02000003 RID: 3
		[StructLayout(2)]
		public struct WeightInfo
		{
			// Token: 0x0600000B RID: 11 RVA: 0x00002310 File Offset: 0x00000510
			// Note: this type is marked as 'beforefieldinit'.
			static WeightInfo()
			{
				Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimationOutputWeightProcessor>.NativeClassPtr, "WeightInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr);
				AnimationOutputWeightProcessor.WeightInfo.NativeFieldInfoPtr_mixer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr, "mixer");
				AnimationOutputWeightProcessor.WeightInfo.NativeFieldInfoPtr_parentMixer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr, "parentMixer");
				AnimationOutputWeightProcessor.WeightInfo.NativeFieldInfoPtr_port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr, "port");
			}

			// Token: 0x0600000C RID: 12 RVA: 0x00002377 File Offset: 0x00000577
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AnimationOutputWeightProcessor.WeightInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x04000007 RID: 7
			private static readonly IntPtr NativeFieldInfoPtr_mixer;

			// Token: 0x04000008 RID: 8
			private static readonly IntPtr NativeFieldInfoPtr_parentMixer;

			// Token: 0x04000009 RID: 9
			private static readonly IntPtr NativeFieldInfoPtr_port;

			// Token: 0x0400000A RID: 10
			[FieldOffset(0)]
			public Playable mixer;

			// Token: 0x0400000B RID: 11
			[FieldOffset(16)]
			public Playable parentMixer;

			// Token: 0x0400000C RID: 12
			[FieldOffset(32)]
			public int port;
		}
	}
}
