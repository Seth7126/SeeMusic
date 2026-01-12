using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Timeline
{
	// Token: 0x02000049 RID: 73
	public static class TimelineCreateUtilities : Object
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x00015ABC File Offset: 0x00013CBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136563, RefRangeEnd = 1136564, XrefRangeStart = 1136524, XrefRangeEnd = 1136563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenerateUniqueActorName(List<ScriptableObject> tracks, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tracks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.NativeMethodInfoPtr_GenerateUniqueActorName_Public_Static_String_List_1_ScriptableObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00015B28 File Offset: 0x00013D28
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1136574, RefRangeEnd = 1136579, XrefRangeStart = 1136564, XrefRangeEnd = 1136574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SaveAssetIntoObject(Object childAsset, Object masterAsset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(masterAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.NativeMethodInfoPtr_SaveAssetIntoObject_Public_Static_Void_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00015B8C File Offset: 0x00013D8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1136606, RefRangeEnd = 1136609, XrefRangeStart = 1136579, XrefRangeEnd = 1136606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationClip CreateAnimationClipForTrack(string name, TrackAsset track, bool isLegacy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(track);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLegacy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.NativeMethodInfoPtr_CreateAnimationClipForTrack_Public_Static_AnimationClip_String_TrackAsset_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr3) : null;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00015C18 File Offset: 0x00013E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136656, RefRangeEnd = 1136657, XrefRangeStart = 1136609, XrefRangeEnd = 1136656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidateParentTrack(TrackAsset parent, Type childType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.NativeMethodInfoPtr_ValidateParentTrack_Public_Static_Boolean_TrackAsset_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00015C88 File Offset: 0x00013E88
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineCreateUtilities()
		{
			Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelineCreateUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr);
			TimelineCreateUtilities.NativeMethodInfoPtr_GenerateUniqueActorName_Public_Static_String_List_1_ScriptableObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, 100663837);
			TimelineCreateUtilities.NativeMethodInfoPtr_SaveAssetIntoObject_Public_Static_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, 100663838);
			TimelineCreateUtilities.NativeMethodInfoPtr_CreateAnimationClipForTrack_Public_Static_AnimationClip_String_TrackAsset_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, 100663839);
			TimelineCreateUtilities.NativeMethodInfoPtr_ValidateParentTrack_Public_Static_Boolean_TrackAsset_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, 100663840);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000225C File Offset: 0x0000045C
		public TimelineCreateUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUniqueActorName_Public_Static_String_List_1_ScriptableObject_String_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_SaveAssetIntoObject_Public_Static_Void_Object_Object_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnimationClipForTrack_Public_Static_AnimationClip_String_TrackAsset_Boolean_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_ValidateParentTrack_Public_Static_Boolean_TrackAsset_Type_0;

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("UnityEngine.Timeline.TimelineCreateUtilities/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : Object
		{
			// Token: 0x060003F1 RID: 1009 RVA: 0x00015D08 File Offset: 0x00013F08
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00015D54 File Offset: 0x00013F54
			[CallerCount(0)]
			public unsafe bool _GenerateUniqueActorName_b__0(ScriptableObject x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__GenerateUniqueActorName_b__0_Internal_Boolean_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00015DBC File Offset: 0x00013FBC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663841);
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__GenerateUniqueActorName_b__0_Internal_Boolean_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663842);
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x0000225C File Offset: 0x0000045C
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00015E24 File Offset: 0x00014024
			// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00015E4D File Offset: 0x0001404D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeMethodInfoPtr__GenerateUniqueActorName_b__0_Internal_Boolean_ScriptableObject_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("UnityEngine.Timeline.TimelineCreateUtilities/<>c__DisplayClass0_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStreUnique : Object
		{
			// Token: 0x060003F7 RID: 1015 RVA: 0x00015E74 File Offset: 0x00014074
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStreUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x00015EC0 File Offset: 0x000140C0
			[CallerCount(0)]
			public unsafe bool _GenerateUniqueActorName_b__1(ScriptableObject x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeMethodInfoPtr__GenerateUniqueActorName_b__1_Internal_Boolean_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003F9 RID: 1017 RVA: 0x00015F28 File Offset: 0x00014128
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStreUnique()
			{
				Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineCreateUtilities>.NativeClassPtr, "<>c__DisplayClass0_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr);
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr, "result");
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr, 100663843);
				TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeMethodInfoPtr__GenerateUniqueActorName_b__1_Internal_Boolean_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique>.NativeClassPtr, 100663844);
			}

			// Token: 0x060003FA RID: 1018 RVA: 0x0000225C File Offset: 0x0000045C
			public ObjectCompilerGeneratedNPrivateSealedStreUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x060003FB RID: 1019 RVA: 0x00015F90 File Offset: 0x00014190
			// (set) Token: 0x060003FC RID: 1020 RVA: 0x00015FB9 File Offset: 0x000141B9
			public unsafe string result
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeFieldInfoPtr_result);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineCreateUtilities.ObjectCompilerGeneratedNPrivateSealedStreUnique.NativeFieldInfoPtr_result), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeFieldInfoPtr_result;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeMethodInfoPtr__GenerateUniqueActorName_b__1_Internal_Boolean_ScriptableObject_0;
		}
	}
}
