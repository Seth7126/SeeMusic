using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000243 RID: 579
	public sealed class AsyncLocal<T> : Object
	{
		// Token: 0x06001CDC RID: 7388 RVA: 0x000AD420 File Offset: 0x000AB620
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncLocal()
		{
			Il2CppClassPointerStore<AsyncLocal<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "AsyncLocal`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncLocal<T>>.NativeClassPtr);
			AsyncLocal<T>.NativeFieldInfoPtr_m_valueChangedHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncLocal<T>>.NativeClassPtr, "m_valueChangedHandler");
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0000215C File Offset: 0x0000035C
		public AsyncLocal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x000AD4A0 File Offset: 0x000AB6A0
		// (set) Token: 0x06001CDF RID: 7391 RVA: 0x000AD4D4 File Offset: 0x000AB6D4
		public unsafe Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocal<T>.NativeFieldInfoPtr_m_valueChangedHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AsyncLocalValueChangedArgs<T>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncLocal<T>.NativeFieldInfoPtr_m_valueChangedHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001C7A RID: 7290
		private static readonly IntPtr NativeFieldInfoPtr_m_valueChangedHandler;
	}
}
