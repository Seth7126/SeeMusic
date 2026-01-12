using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020001DC RID: 476
	public class fluid_tuning : Object
	{
		// Token: 0x060055BF RID: 21951 RVA: 0x001D1BA4 File Offset: 0x001CFDA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 206467, XrefRangeEnd = 206473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_tuning(string pname, int pbank, int pprog)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pbank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pprog;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060055C0 RID: 21952 RVA: 0x001D1C2C File Offset: 0x001CFE2C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_tuning_set_name(string pname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_name_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060055C1 RID: 21953 RVA: 0x001D1C88 File Offset: 0x001CFE88
		[CallerCount(0)]
		public unsafe static string fluid_tuning_get_name(fluid_tuning tuning)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tuning);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_get_name_Private_Static_String_fluid_tuning_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060055C2 RID: 21954 RVA: 0x001D1CDC File Offset: 0x001CFEDC
		[CallerCount(0)]
		public unsafe void fluid_tuning_set_key(int key, float ppitch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_key_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060055C3 RID: 21955 RVA: 0x001D1D44 File Offset: 0x001CFF44
		[CallerCount(0)]
		public unsafe void fluid_tuning_set_octave(Il2CppStructArray<float> pitch_deriv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pitch_deriv);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_octave_Private_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060055C4 RID: 21956 RVA: 0x001D1DA0 File Offset: 0x001CFFA0
		[CallerCount(0)]
		public unsafe void fluid_tuning_set_all(Il2CppStructArray<float> ppitch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ppitch);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_all_Private_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060055C5 RID: 21957 RVA: 0x001D1DFC File Offset: 0x001CFFFC
		[CallerCount(0)]
		public unsafe void fluid_tuning_set_pitch(int key, float ppitch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_pitch_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060055C6 RID: 21958 RVA: 0x001D1E64 File Offset: 0x001D0064
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_tuning()
		{
			Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_tuning");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr);
			fluid_tuning.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, "name");
			fluid_tuning.NativeFieldInfoPtr_bank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, "bank");
			fluid_tuning.NativeFieldInfoPtr_prog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, "prog");
			fluid_tuning.NativeFieldInfoPtr_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, "pitch");
			fluid_tuning.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677263);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_name_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677264);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_get_name_Private_Static_String_fluid_tuning_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677265);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_key_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677266);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_octave_Private_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677267);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_all_Private_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677268);
			fluid_tuning.NativeMethodInfoPtr_fluid_tuning_set_pitch_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_tuning>.NativeClassPtr, 100677269);
		}

		// Token: 0x060055C7 RID: 21959 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_tuning(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060055C8 RID: 21960 RVA: 0x001D1F70 File Offset: 0x001D0170
		// (set) Token: 0x060055C9 RID: 21961 RVA: 0x001D1F99 File Offset: 0x001D0199
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060055CA RID: 21962 RVA: 0x001D1FC0 File Offset: 0x001D01C0
		// (set) Token: 0x060055CB RID: 21963 RVA: 0x001D1FE8 File Offset: 0x001D01E8
		public unsafe int bank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_bank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_bank)) = value;
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060055CC RID: 21964 RVA: 0x001D200C File Offset: 0x001D020C
		// (set) Token: 0x060055CD RID: 21965 RVA: 0x001D2034 File Offset: 0x001D0234
		public unsafe int prog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_prog);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_prog)) = value;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x001D2058 File Offset: 0x001D0258
		// (set) Token: 0x060055CF RID: 21967 RVA: 0x001D208C File Offset: 0x001D028C
		public unsafe Il2CppStructArray<float> pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_pitch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_tuning.NativeFieldInfoPtr_pitch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004665 RID: 18021
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04004666 RID: 18022
		private static readonly IntPtr NativeFieldInfoPtr_bank;

		// Token: 0x04004667 RID: 18023
		private static readonly IntPtr NativeFieldInfoPtr_prog;

		// Token: 0x04004668 RID: 18024
		private static readonly IntPtr NativeFieldInfoPtr_pitch;

		// Token: 0x04004669 RID: 18025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_0;

		// Token: 0x0400466A RID: 18026
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_set_name_Private_Void_String_0;

		// Token: 0x0400466B RID: 18027
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_get_name_Private_Static_String_fluid_tuning_0;

		// Token: 0x0400466C RID: 18028
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_set_key_Private_Void_Int32_Single_0;

		// Token: 0x0400466D RID: 18029
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_set_octave_Private_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x0400466E RID: 18030
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_set_all_Private_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x0400466F RID: 18031
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tuning_set_pitch_Private_Void_Int32_Single_0;
	}
}
