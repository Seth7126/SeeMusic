using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006C1 RID: 1729
	public class IDictionaryEnumerator : Il2CppObjectBase
	{
		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x060053AB RID: 21419 RVA: 0x001C3428 File Offset: 0x001C1628
		public unsafe virtual Object Key
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDictionaryEnumerator.NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x060053AC RID: 21420 RVA: 0x001C348C File Offset: 0x001C168C
		public unsafe virtual Object Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDictionaryEnumerator.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x060053AD RID: 21421 RVA: 0x001C34F0 File Offset: 0x001C16F0
		public unsafe virtual DictionaryEntry Entry
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDictionaryEnumerator.NativeMethodInfoPtr_get_Entry_Public_Abstract_Virtual_New_get_DictionaryEntry_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DictionaryEntry(intPtr);
			}
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x001C3548 File Offset: 0x001C1748
		// Note: this type is marked as 'beforefieldinit'.
		static IDictionaryEnumerator()
		{
			Il2CppClassPointerStore<IDictionaryEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "IDictionaryEnumerator");
			IDictionaryEnumerator.NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDictionaryEnumerator>.NativeClassPtr, 100674411);
			IDictionaryEnumerator.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDictionaryEnumerator>.NativeClassPtr, 100674412);
			IDictionaryEnumerator.NativeMethodInfoPtr_get_Entry_Public_Abstract_Virtual_New_get_DictionaryEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDictionaryEnumerator>.NativeClassPtr, 100674413);
		}

		// Token: 0x060053AF RID: 21423 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDictionaryEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040046D0 RID: 18128
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x040046D1 RID: 18129
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x040046D2 RID: 18130
		private static readonly IntPtr NativeMethodInfoPtr_get_Entry_Public_Abstract_Virtual_New_get_DictionaryEntry_0;
	}
}
