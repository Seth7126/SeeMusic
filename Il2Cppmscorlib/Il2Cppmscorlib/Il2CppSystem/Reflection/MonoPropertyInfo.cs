using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200063A RID: 1594
	public sealed class MonoPropertyInfo : ValueType
	{
		// Token: 0x06004AD1 RID: 19153 RVA: 0x00195360 File Offset: 0x00193560
		// Note: this type is marked as 'beforefieldinit'.
		static MonoPropertyInfo()
		{
			Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MonoPropertyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr);
			MonoPropertyInfo.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "parent");
			MonoPropertyInfo.NativeFieldInfoPtr_declaring_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "declaring_type");
			MonoPropertyInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "name");
			MonoPropertyInfo.NativeFieldInfoPtr_get_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "get_method");
			MonoPropertyInfo.NativeFieldInfoPtr_set_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "set_method");
			MonoPropertyInfo.NativeFieldInfoPtr_attrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr, "attrs");
		}

		// Token: 0x06004AD2 RID: 19154 RVA: 0x00007B0B File Offset: 0x00005D0B
		public MonoPropertyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x00195408 File Offset: 0x00193608
		public MonoPropertyInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoPropertyInfo>.NativeClassPtr))
		{
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06004AD4 RID: 19156 RVA: 0x0019541C File Offset: 0x0019361C
		// (set) Token: 0x06004AD5 RID: 19157 RVA: 0x00195450 File Offset: 0x00193650
		public unsafe Type parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x06004AD6 RID: 19158 RVA: 0x00195478 File Offset: 0x00193678
		// (set) Token: 0x06004AD7 RID: 19159 RVA: 0x001954AC File Offset: 0x001936AC
		public unsafe Type declaring_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_declaring_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_declaring_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x06004AD8 RID: 19160 RVA: 0x001954D4 File Offset: 0x001936D4
		// (set) Token: 0x06004AD9 RID: 19161 RVA: 0x001954FD File Offset: 0x001936FD
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x06004ADA RID: 19162 RVA: 0x00195524 File Offset: 0x00193724
		// (set) Token: 0x06004ADB RID: 19163 RVA: 0x00195558 File Offset: 0x00193758
		public unsafe MethodInfo get_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_get_method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_get_method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06004ADC RID: 19164 RVA: 0x00195580 File Offset: 0x00193780
		// (set) Token: 0x06004ADD RID: 19165 RVA: 0x001955B4 File Offset: 0x001937B4
		public unsafe MethodInfo set_method
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_set_method);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_set_method), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06004ADE RID: 19166 RVA: 0x001955DC File Offset: 0x001937DC
		// (set) Token: 0x06004ADF RID: 19167 RVA: 0x00195604 File Offset: 0x00193804
		public unsafe PropertyAttributes attrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_attrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoPropertyInfo.NativeFieldInfoPtr_attrs)) = value;
			}
		}

		// Token: 0x04003EE0 RID: 16096
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x04003EE1 RID: 16097
		private static readonly IntPtr NativeFieldInfoPtr_declaring_type;

		// Token: 0x04003EE2 RID: 16098
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003EE3 RID: 16099
		private static readonly IntPtr NativeFieldInfoPtr_get_method;

		// Token: 0x04003EE4 RID: 16100
		private static readonly IntPtr NativeFieldInfoPtr_set_method;

		// Token: 0x04003EE5 RID: 16101
		private static readonly IntPtr NativeFieldInfoPtr_attrs;
	}
}
