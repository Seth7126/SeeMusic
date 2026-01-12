using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200049E RID: 1182
	public class MethodReturnDictionary : MessageDictionary
	{
		// Token: 0x0600395E RID: 14686 RVA: 0x0013D8CC File Offset: 0x0013BACC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1326313, RefRangeEnd = 1326316, XrefRangeStart = 1326298, XrefRangeEnd = 1326313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodReturnDictionary(IMethodReturnMessage message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodReturnDictionary.NativeMethodInfoPtr__ctor_Public_Void_IMethodReturnMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0013D930 File Offset: 0x0013BB30
		// Note: this type is marked as 'beforefieldinit'.
		static MethodReturnDictionary()
		{
			Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "MethodReturnDictionary");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr);
			MethodReturnDictionary.NativeFieldInfoPtr_InternalReturnKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr, "InternalReturnKeys");
			MethodReturnDictionary.NativeFieldInfoPtr_InternalExceptionKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr, "InternalExceptionKeys");
			MethodReturnDictionary.NativeMethodInfoPtr__ctor_Public_Void_IMethodReturnMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodReturnDictionary>.NativeClassPtr, 100671262);
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x00138D68 File Offset: 0x00136F68
		public MethodReturnDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06003961 RID: 14689 RVA: 0x0013D99C File Offset: 0x0013BB9C
		// (set) Token: 0x06003962 RID: 14690 RVA: 0x0013D9C7 File Offset: 0x0013BBC7
		public unsafe static Il2CppStringArray InternalReturnKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MethodReturnDictionary.NativeFieldInfoPtr_InternalReturnKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MethodReturnDictionary.NativeFieldInfoPtr_InternalReturnKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06003963 RID: 14691 RVA: 0x0013D9DC File Offset: 0x0013BBDC
		// (set) Token: 0x06003964 RID: 14692 RVA: 0x0013DA07 File Offset: 0x0013BC07
		public unsafe static Il2CppStringArray InternalExceptionKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MethodReturnDictionary.NativeFieldInfoPtr_InternalExceptionKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MethodReturnDictionary.NativeFieldInfoPtr_InternalExceptionKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400310E RID: 12558
		private static readonly IntPtr NativeFieldInfoPtr_InternalReturnKeys;

		// Token: 0x0400310F RID: 12559
		private static readonly IntPtr NativeFieldInfoPtr_InternalExceptionKeys;

		// Token: 0x04003110 RID: 12560
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMethodReturnMessage_0;
	}
}
