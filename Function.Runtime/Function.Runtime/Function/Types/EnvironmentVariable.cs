using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class EnvironmentVariable : Object
	{
		// Token: 0x060000AA RID: 170 RVA: 0x000046AC File Offset: 0x000028AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnvironmentVariable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentVariable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000046F8 File Offset: 0x000028F8
		// Note: this type is marked as 'beforefieldinit'.
		static EnvironmentVariable()
		{
			Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "EnvironmentVariable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr);
			EnvironmentVariable.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr, "name");
			EnvironmentVariable.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr, "value");
			EnvironmentVariable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentVariable>.NativeClassPtr, 100663331);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000025B8 File Offset: 0x000007B8
		public EnvironmentVariable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004764 File Offset: 0x00002964
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000478D File Offset: 0x0000298D
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariable.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariable.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000047B4 File Offset: 0x000029B4
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x000047DD File Offset: 0x000029DD
		public unsafe string value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariable.NativeFieldInfoPtr_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvironmentVariable.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
