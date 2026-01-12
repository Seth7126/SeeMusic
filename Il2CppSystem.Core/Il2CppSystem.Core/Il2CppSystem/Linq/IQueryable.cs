using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Linq
{
	// Token: 0x0200001D RID: 29
	public class IQueryable<T> : Il2CppObjectBase
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000AD84 File Offset: 0x00008F84
		// Note: this type is marked as 'beforefieldinit'.
		static IQueryable()
		{
			Il2CppClassPointerStore<IQueryable<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "IQueryable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public IQueryable(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
