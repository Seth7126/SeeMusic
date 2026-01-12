using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005AC RID: 1452
	public sealed class Ephemeron : ValueType
	{
		// Token: 0x0600448E RID: 17550 RVA: 0x00171430 File Offset: 0x0016F630
		// Note: this type is marked as 'beforefieldinit'.
		static Ephemeron()
		{
			Il2CppClassPointerStore<Ephemeron>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "Ephemeron");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Ephemeron>.NativeClassPtr);
			Ephemeron.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ephemeron>.NativeClassPtr, "key");
			Ephemeron.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ephemeron>.NativeClassPtr, "value");
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x00007B0B File Offset: 0x00005D0B
		public Ephemeron(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x00171488 File Offset: 0x0016F688
		public Ephemeron()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Ephemeron>.NativeClassPtr))
		{
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06004491 RID: 17553 RVA: 0x0017149C File Offset: 0x0016F69C
		// (set) Token: 0x06004492 RID: 17554 RVA: 0x001714D0 File Offset: 0x0016F6D0
		public unsafe Object key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Ephemeron.NativeFieldInfoPtr_key);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Ephemeron.NativeFieldInfoPtr_key), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06004493 RID: 17555 RVA: 0x001714F8 File Offset: 0x0016F6F8
		// (set) Token: 0x06004494 RID: 17556 RVA: 0x0017152C File Offset: 0x0016F72C
		public unsafe Object value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Ephemeron.NativeFieldInfoPtr_value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Ephemeron.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003909 RID: 14601
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x0400390A RID: 14602
		private static readonly IntPtr NativeFieldInfoPtr_value;
	}
}
