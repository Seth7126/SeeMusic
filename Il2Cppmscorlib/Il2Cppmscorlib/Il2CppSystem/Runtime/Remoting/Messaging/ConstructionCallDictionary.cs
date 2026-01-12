using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Activation;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200048C RID: 1164
	public class ConstructionCallDictionary : MessageDictionary
	{
		// Token: 0x06003868 RID: 14440 RVA: 0x00138B90 File Offset: 0x00136D90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1325178, RefRangeEnd = 1325179, XrefRangeStart = 1325171, XrefRangeEnd = 1325178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstructionCallDictionary(IConstructionCallMessage message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCallDictionary.NativeMethodInfoPtr__ctor_Public_Void_IConstructionCallMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x00138BF4 File Offset: 0x00136DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325179, XrefRangeEnd = 1325238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetMethodProperty(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCallDictionary.NativeMethodInfoPtr_GetMethodProperty_Protected_Virtual_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x00138C6C File Offset: 0x00136E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325238, XrefRangeEnd = 1325362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetMethodProperty(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCallDictionary.NativeMethodInfoPtr_SetMethodProperty_Protected_Virtual_Void_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x00138CE8 File Offset: 0x00136EE8
		// Note: this type is marked as 'beforefieldinit'.
		static ConstructionCallDictionary()
		{
			Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "ConstructionCallDictionary");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr);
			ConstructionCallDictionary.NativeFieldInfoPtr_InternalKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr, "InternalKeys");
			ConstructionCallDictionary.NativeMethodInfoPtr__ctor_Public_Void_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr, 100671134);
			ConstructionCallDictionary.NativeMethodInfoPtr_GetMethodProperty_Protected_Virtual_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr, 100671135);
			ConstructionCallDictionary.NativeMethodInfoPtr_SetMethodProperty_Protected_Virtual_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCallDictionary>.NativeClassPtr, 100671136);
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x00138D68 File Offset: 0x00136F68
		public ConstructionCallDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x00138D74 File Offset: 0x00136F74
		// (set) Token: 0x0600386E RID: 14446 RVA: 0x00138D9F File Offset: 0x00136F9F
		public unsafe static Il2CppStringArray InternalKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConstructionCallDictionary.NativeFieldInfoPtr_InternalKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConstructionCallDictionary.NativeFieldInfoPtr_InternalKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003068 RID: 12392
		private static readonly IntPtr NativeFieldInfoPtr_InternalKeys;

		// Token: 0x04003069 RID: 12393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IConstructionCallMessage_0;

		// Token: 0x0400306A RID: 12394
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodProperty_Protected_Virtual_Object_String_0;

		// Token: 0x0400306B RID: 12395
		private static readonly IntPtr NativeMethodInfoPtr_SetMethodProperty_Protected_Virtual_Void_String_Object_0;
	}
}
