using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class Parameter : Object
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00005470 File Offset: 0x00003670
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Parameter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Parameter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Parameter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000054BC File Offset: 0x000036BC
		// Note: this type is marked as 'beforefieldinit'.
		static Parameter()
		{
			Il2CppClassPointerStore<Parameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "Parameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Parameter>.NativeClassPtr);
			Parameter.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "name");
			Parameter.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "type");
			Parameter.NativeFieldInfoPtr_description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "description");
			Parameter.NativeFieldInfoPtr_optional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "optional");
			Parameter.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "range");
			Parameter.NativeFieldInfoPtr_enumeration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "enumeration");
			Parameter.NativeFieldInfoPtr_defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Parameter>.NativeClassPtr, "defaultValue");
			Parameter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Parameter>.NativeClassPtr, 100663337);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000025B8 File Offset: 0x000007B8
		public Parameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000558C File Offset: 0x0000378C
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000055B5 File Offset: 0x000037B5
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000055DC File Offset: 0x000037DC
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00005610 File Offset: 0x00003810
		public unsafe Nullable<Dtype> type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Dtype>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005638 File Offset: 0x00003838
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00005661 File Offset: 0x00003861
		public unsafe string description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00005688 File Offset: 0x00003888
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000056BC File Offset: 0x000038BC
		public unsafe Nullable<bool> optional
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_optional);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_optional), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000056E4 File Offset: 0x000038E4
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00005718 File Offset: 0x00003918
		public unsafe Il2CppStructArray<float> range
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_range);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_range), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00005740 File Offset: 0x00003940
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00005774 File Offset: 0x00003974
		public unsafe Il2CppReferenceArray<EnumerationMember> enumeration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_enumeration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EnumerationMember>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_enumeration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000579C File Offset: 0x0000399C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000057D0 File Offset: 0x000039D0
		public unsafe Value defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_defaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Parameter.NativeFieldInfoPtr_defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_description;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr_optional;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_enumeration;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_defaultValue;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
