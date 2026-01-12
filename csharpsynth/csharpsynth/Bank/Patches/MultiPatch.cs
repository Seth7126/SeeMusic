using System;
using AudioSynthesis.Sf2;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000041 RID: 65
	public class MultiPatch : Patch
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000D9F4 File Offset: 0x0000BBF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126025, RefRangeEnd = 1126027, XrefRangeStart = 1126023, XrefRangeEnd = 1126025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MultiPatch(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000DA58 File Offset: 0x0000BC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126039, RefRangeEnd = 1126040, XrefRangeStart = 1126027, XrefRangeEnd = 1126039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindPatches(int channel, int key, int velocity, Il2CppReferenceArray<Patch> layers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(layers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.NativeMethodInfoPtr_FindPatches_Public_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_Patch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126040, XrefRangeEnd = 1126046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000DB6C File Offset: 0x0000BD6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126046, XrefRangeEnd = 1126052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126052, XrefRangeEnd = 1126058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126058, XrefRangeEnd = 1126122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Load(DescriptorList description, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126148, RefRangeEnd = 1126149, XrefRangeStart = 1126122, XrefRangeEnd = 1126148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSf2(Il2CppReferenceArray<Sf2Region> regions, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.NativeMethodInfoPtr_LoadSf2_Public_Void_Il2CppReferenceArray_1_Sf2Region_AssetManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126149, XrefRangeEnd = 1126158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126159, RefRangeEnd = 1126161, XrefRangeStart = 1126158, XrefRangeEnd = 1126159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetermineIntervalType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.NativeMethodInfoPtr_DetermineIntervalType_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		// Note: this type is marked as 'beforefieldinit'.
		static MultiPatch()
		{
			Il2CppClassPointerStore<MultiPatch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "MultiPatch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr);
			MultiPatch.NativeFieldInfoPtr_iType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, "iType");
			MultiPatch.NativeFieldInfoPtr_intervalList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, "intervalList");
			MultiPatch.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663518);
			MultiPatch.NativeMethodInfoPtr_FindPatches_Public_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_Patch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663519);
			MultiPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663520);
			MultiPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663521);
			MultiPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663522);
			MultiPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663523);
			MultiPatch.NativeMethodInfoPtr_LoadSf2_Public_Void_Il2CppReferenceArray_1_Sf2Region_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663524);
			MultiPatch.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663525);
			MultiPatch.NativeMethodInfoPtr_DetermineIntervalType_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, 100663526);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000D258 File Offset: 0x0000B458
		public MultiPatch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000DF1C File Offset: 0x0000C11C
		public unsafe MultiPatch.IntervalType iType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.NativeFieldInfoPtr_iType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.NativeFieldInfoPtr_iType)) = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000DF40 File Offset: 0x0000C140
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000DF74 File Offset: 0x0000C174
		public unsafe Il2CppReferenceArray<MultiPatch.PatchInterval> intervalList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.NativeFieldInfoPtr_intervalList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MultiPatch.PatchInterval>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.NativeFieldInfoPtr_intervalList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_iType;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_intervalList;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_FindPatches_Public_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_Patch_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_LoadSf2_Public_Void_Il2CppReferenceArray_1_Sf2Region_AssetManager_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_DetermineIntervalType_Private_Void_0;

		// Token: 0x02000042 RID: 66
		public class PatchInterval : Object
		{
			// Token: 0x060002E2 RID: 738 RVA: 0x0000DF9C File Offset: 0x0000C19C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1125988, RefRangeEnd = 1125990, XrefRangeStart = 1125986, XrefRangeEnd = 1125988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PatchInterval(Patch patch, byte startChannel, byte endChannel, byte startKey, byte endKey, byte startVelocity, byte endVelocity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(patch);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startChannel;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endChannel;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startKey;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endKey;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startVelocity;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endVelocity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.PatchInterval.NativeMethodInfoPtr__ctor_Public_Void_Patch_Byte_Byte_Byte_Byte_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E3 RID: 739 RVA: 0x0000E070 File Offset: 0x0000C270
			[CallerCount(0)]
			public unsafe bool CheckAllIntervals(int channel, int key, int velocity)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref channel;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckAllIntervals_Public_Boolean_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002E4 RID: 740 RVA: 0x0000E0F8 File Offset: 0x0000C2F8
			[CallerCount(0)]
			public unsafe bool CheckChannelAndKey(int channel, int key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref channel;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckChannelAndKey_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002E5 RID: 741 RVA: 0x0000E170 File Offset: 0x0000C370
			[CallerCount(0)]
			public unsafe bool CheckKeyAndVelocity(int key, int velocity)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckKeyAndVelocity_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x0000E1E8 File Offset: 0x0000C3E8
			[CallerCount(0)]
			public unsafe bool CheckKey(int key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckKey_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x0000E24C File Offset: 0x0000C44C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125990, XrefRangeEnd = 1126023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MultiPatch.PatchInterval.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x0000E2A4 File Offset: 0x0000C4A4
			// Note: this type is marked as 'beforefieldinit'.
			static PatchInterval()
			{
				Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MultiPatch>.NativeClassPtr, "PatchInterval");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr);
				MultiPatch.PatchInterval.NativeFieldInfoPtr_patch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "patch");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_startChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "startChannel");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_startKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "startKey");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_startVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "startVelocity");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_endChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "endChannel");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_endKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "endKey");
				MultiPatch.PatchInterval.NativeFieldInfoPtr_endVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, "endVelocity");
				MultiPatch.PatchInterval.NativeMethodInfoPtr__ctor_Public_Void_Patch_Byte_Byte_Byte_Byte_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663527);
				MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckAllIntervals_Public_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663528);
				MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckChannelAndKey_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663529);
				MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckKeyAndVelocity_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663530);
				MultiPatch.PatchInterval.NativeMethodInfoPtr_CheckKey_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663531);
				MultiPatch.PatchInterval.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultiPatch.PatchInterval>.NativeClassPtr, 100663532);
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x0000245C File Offset: 0x0000065C
			public PatchInterval(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x060002EA RID: 746 RVA: 0x0000E3D4 File Offset: 0x0000C5D4
			// (set) Token: 0x060002EB RID: 747 RVA: 0x0000E408 File Offset: 0x0000C608
			public unsafe Patch patch
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_patch);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Patch>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_patch), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x060002EC RID: 748 RVA: 0x0000E430 File Offset: 0x0000C630
			// (set) Token: 0x060002ED RID: 749 RVA: 0x0000E458 File Offset: 0x0000C658
			public unsafe byte startChannel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startChannel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startChannel)) = value;
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0000E47C File Offset: 0x0000C67C
			// (set) Token: 0x060002EF RID: 751 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
			public unsafe byte startKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startKey);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startKey)) = value;
				}
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000E4C8 File Offset: 0x0000C6C8
			// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
			public unsafe byte startVelocity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startVelocity);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_startVelocity)) = value;
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000E514 File Offset: 0x0000C714
			// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000E53C File Offset: 0x0000C73C
			public unsafe byte endChannel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endChannel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endChannel)) = value;
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060002F4 RID: 756 RVA: 0x0000E560 File Offset: 0x0000C760
			// (set) Token: 0x060002F5 RID: 757 RVA: 0x0000E588 File Offset: 0x0000C788
			public unsafe byte endKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endKey);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endKey)) = value;
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000E5AC File Offset: 0x0000C7AC
			// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
			public unsafe byte endVelocity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endVelocity);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultiPatch.PatchInterval.NativeFieldInfoPtr_endVelocity)) = value;
				}
			}

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeFieldInfoPtr_patch;

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeFieldInfoPtr_startChannel;

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeFieldInfoPtr_startKey;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeFieldInfoPtr_startVelocity;

			// Token: 0x0400028B RID: 651
			private static readonly IntPtr NativeFieldInfoPtr_endChannel;

			// Token: 0x0400028C RID: 652
			private static readonly IntPtr NativeFieldInfoPtr_endKey;

			// Token: 0x0400028D RID: 653
			private static readonly IntPtr NativeFieldInfoPtr_endVelocity;

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Patch_Byte_Byte_Byte_Byte_Byte_Byte_0;

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeMethodInfoPtr_CheckAllIntervals_Public_Boolean_Int32_Int32_Int32_0;

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeMethodInfoPtr_CheckChannelAndKey_Public_Boolean_Int32_Int32_0;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeMethodInfoPtr_CheckKeyAndVelocity_Public_Boolean_Int32_Int32_0;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeMethodInfoPtr_CheckKey_Public_Boolean_Int32_0;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x02000043 RID: 67
		public enum IntervalType
		{
			// Token: 0x04000295 RID: 661
			Channel_Key_Velocity,
			// Token: 0x04000296 RID: 662
			Channel_Key,
			// Token: 0x04000297 RID: 663
			Key_Velocity,
			// Token: 0x04000298 RID: 664
			Key
		}
	}
}
