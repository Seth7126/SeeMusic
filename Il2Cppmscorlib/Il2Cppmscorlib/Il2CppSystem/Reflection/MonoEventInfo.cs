using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000631 RID: 1585
	public sealed class MonoEventInfo : ValueType
	{
		// Token: 0x060049BC RID: 18876 RVA: 0x0018E6B0 File Offset: 0x0018C8B0
		// Note: this type is marked as 'beforefieldinit'.
		static MonoEventInfo()
		{
			Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MonoEventInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr);
			MonoEventInfo.NativeFieldInfoPtr_declaring_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "declaring_type");
			MonoEventInfo.NativeFieldInfoPtr_reflected_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "reflected_type");
			MonoEventInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "name");
			MonoEventInfo.NativeFieldInfoPtr_add_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "add_method");
			MonoEventInfo.NativeFieldInfoPtr_remove_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "remove_method");
			MonoEventInfo.NativeFieldInfoPtr_raise_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "raise_method");
			MonoEventInfo.NativeFieldInfoPtr_attrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "attrs");
			MonoEventInfo.NativeFieldInfoPtr_other_methods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr, "other_methods");
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x00007B0B File Offset: 0x00005D0B
		public MonoEventInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x0018E780 File Offset: 0x0018C980
		public MonoEventInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoEventInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x060049BF RID: 18879 RVA: 0x0018E794 File Offset: 0x0018C994
		// (set) Token: 0x060049C0 RID: 18880 RVA: 0x0018E7C8 File Offset: 0x0018C9C8
		public unsafe Type declaring_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_declaring_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_declaring_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060049C1 RID: 18881 RVA: 0x0018E7F0 File Offset: 0x0018C9F0
		// (set) Token: 0x060049C2 RID: 18882 RVA: 0x0018E824 File Offset: 0x0018CA24
		public unsafe Type reflected_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_reflected_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_reflected_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060049C3 RID: 18883 RVA: 0x0018E84C File Offset: 0x0018CA4C
		// (set) Token: 0x060049C4 RID: 18884 RVA: 0x0018E875 File Offset: 0x0018CA75
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060049C5 RID: 18885 RVA: 0x0018E89C File Offset: 0x0018CA9C
		// (set) Token: 0x060049C6 RID: 18886 RVA: 0x0018E8D0 File Offset: 0x0018CAD0
		public unsafe MethodInfo add_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_add_method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_add_method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060049C7 RID: 18887 RVA: 0x0018E8F8 File Offset: 0x0018CAF8
		// (set) Token: 0x060049C8 RID: 18888 RVA: 0x0018E92C File Offset: 0x0018CB2C
		public unsafe MethodInfo remove_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_remove_method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_remove_method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x060049C9 RID: 18889 RVA: 0x0018E954 File Offset: 0x0018CB54
		// (set) Token: 0x060049CA RID: 18890 RVA: 0x0018E988 File Offset: 0x0018CB88
		public unsafe MethodInfo raise_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_raise_method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_raise_method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060049CB RID: 18891 RVA: 0x0018E9B0 File Offset: 0x0018CBB0
		// (set) Token: 0x060049CC RID: 18892 RVA: 0x0018E9D8 File Offset: 0x0018CBD8
		public unsafe EventAttributes attrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_attrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_attrs)) = value;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060049CD RID: 18893 RVA: 0x0018E9FC File Offset: 0x0018CBFC
		// (set) Token: 0x060049CE RID: 18894 RVA: 0x0018EA30 File Offset: 0x0018CC30
		public unsafe Il2CppReferenceArray<MethodInfo> other_methods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_other_methods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoEventInfo.NativeFieldInfoPtr_other_methods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003E02 RID: 15874
		private static readonly IntPtr NativeFieldInfoPtr_declaring_type;

		// Token: 0x04003E03 RID: 15875
		private static readonly IntPtr NativeFieldInfoPtr_reflected_type;

		// Token: 0x04003E04 RID: 15876
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003E05 RID: 15877
		private static readonly IntPtr NativeFieldInfoPtr_add_method;

		// Token: 0x04003E06 RID: 15878
		private static readonly IntPtr NativeFieldInfoPtr_remove_method;

		// Token: 0x04003E07 RID: 15879
		private static readonly IntPtr NativeFieldInfoPtr_raise_method;

		// Token: 0x04003E08 RID: 15880
		private static readonly IntPtr NativeFieldInfoPtr_attrs;

		// Token: 0x04003E09 RID: 15881
		private static readonly IntPtr NativeFieldInfoPtr_other_methods;
	}
}
