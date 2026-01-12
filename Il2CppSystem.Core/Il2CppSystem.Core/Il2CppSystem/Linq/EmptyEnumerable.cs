using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Linq
{
	// Token: 0x02000080 RID: 128
	public class EmptyEnumerable<TElement> : Object
	{
		// Token: 0x06000394 RID: 916 RVA: 0x00019B50 File Offset: 0x00017D50
		// Note: this type is marked as 'beforefieldinit'.
		static EmptyEnumerable()
		{
			Il2CppClassPointerStore<EmptyEnumerable<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "EmptyEnumerable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EmptyEnumerable<TElement>>.NativeClassPtr);
			EmptyEnumerable<TElement>.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EmptyEnumerable<TElement>>.NativeClassPtr, "Instance");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002075 File Offset: 0x00000275
		public EmptyEnumerable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00019BD0 File Offset: 0x00017DD0
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00019BF0 File Offset: 0x00017DF0
		public unsafe static Il2CppArrayBase<TElement> Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EmptyEnumerable<TElement>.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EmptyEnumerable<TElement>.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_Instance;
	}
}
