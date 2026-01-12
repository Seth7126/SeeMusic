using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000356 RID: 854
	public static class EmptyReadOnlyCollection<T> : Object
	{
		// Token: 0x06001C27 RID: 7207 RVA: 0x0009DBB0 File Offset: 0x0009BDB0
		// Note: this type is marked as 'beforefieldinit'.
		static EmptyReadOnlyCollection()
		{
			Il2CppClassPointerStore<EmptyReadOnlyCollection<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "EmptyReadOnlyCollection`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EmptyReadOnlyCollection<T>>.NativeClassPtr);
			EmptyReadOnlyCollection<T>.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EmptyReadOnlyCollection<T>>.NativeClassPtr, "Instance");
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00002075 File Offset: 0x00000275
		public EmptyReadOnlyCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x0009DC30 File Offset: 0x0009BE30
		// (set) Token: 0x06001C2A RID: 7210 RVA: 0x0009DC5B File Offset: 0x0009BE5B
		public unsafe static ReadOnlyCollection<T> Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EmptyReadOnlyCollection<T>.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EmptyReadOnlyCollection<T>.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012F8 RID: 4856
		private static readonly IntPtr NativeFieldInfoPtr_Instance;
	}
}
