using System;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000044 RID: 68
	public class Patch : Object
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
		public unsafe int ExclusiveGroupTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Patch.NativeMethodInfoPtr_get_ExclusiveGroupTarget_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000E648 File Offset: 0x0000C848
		public unsafe int ExclusiveGroup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Patch.NativeMethodInfoPtr_get_ExclusiveGroup_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000E698 File Offset: 0x0000C898
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Patch.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000E6E4 File Offset: 0x0000C8E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126025, RefRangeEnd = 1126027, XrefRangeStart = 1126025, XrefRangeEnd = 1126027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Patch(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Patch>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Patch.NativeMethodInfoPtr__ctor_Protected_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000E748 File Offset: 0x0000C948
		[CallerCount(0)]
		public unsafe virtual void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Patch.NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
		[CallerCount(0)]
		public unsafe virtual bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Patch.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000E848 File Offset: 0x0000CA48
		[CallerCount(0)]
		public unsafe virtual void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Patch.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000E8AC File Offset: 0x0000CAAC
		[CallerCount(0)]
		public unsafe virtual void Load(DescriptorList description, AssetManager assets)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Patch.NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000E928 File Offset: 0x0000CB28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126161, XrefRangeEnd = 1126164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Patch.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000E980 File Offset: 0x0000CB80
		// Note: this type is marked as 'beforefieldinit'.
		static Patch()
		{
			Il2CppClassPointerStore<Patch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "Patch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Patch>.NativeClassPtr);
			Patch.NativeFieldInfoPtr_patchName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Patch>.NativeClassPtr, "patchName");
			Patch.NativeFieldInfoPtr_exTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Patch>.NativeClassPtr, "exTarget");
			Patch.NativeFieldInfoPtr_exGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Patch>.NativeClassPtr, "exGroup");
			Patch.NativeMethodInfoPtr_get_ExclusiveGroupTarget_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663533);
			Patch.NativeMethodInfoPtr_get_ExclusiveGroup_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663534);
			Patch.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663535);
			Patch.NativeMethodInfoPtr__ctor_Protected_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663536);
			Patch.NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663537);
			Patch.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663538);
			Patch.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663539);
			Patch.NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663540);
			Patch.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Patch>.NativeClassPtr, 100663541);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000245C File Offset: 0x0000065C
		public Patch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000EAC9 File Offset: 0x0000CCC9
		public unsafe string patchName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_patchName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_patchName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000EB18 File Offset: 0x0000CD18
		public unsafe int exTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_exTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_exTarget)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000EB64 File Offset: 0x0000CD64
		public unsafe int exGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_exGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Patch.NativeFieldInfoPtr_exGroup)) = value;
			}
		}

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_patchName;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_exTarget;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_exGroup;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_get_ExclusiveGroupTarget_Public_get_Int32_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_get_ExclusiveGroup_Public_get_Int32_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Boolean_VoiceParameters_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_VoiceParameters_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Abstract_Virtual_New_Void_DescriptorList_AssetManager_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
