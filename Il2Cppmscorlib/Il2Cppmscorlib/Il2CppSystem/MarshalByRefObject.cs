using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting;

namespace Il2CppSystem
{
	// Token: 0x0200020D RID: 525
	[Serializable]
	public class MarshalByRefObject : Object
	{
		// Token: 0x060019FA RID: 6650 RVA: 0x0009DCE8 File Offset: 0x0009BEE8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarshalByRefObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalByRefObject.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x0009DD34 File Offset: 0x0009BF34
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x0009DD8C File Offset: 0x0009BF8C
		public unsafe ServerIdentity ObjectIdentity
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1283937, RefRangeEnd = 1283938, XrefRangeStart = 1283931, XrefRangeEnd = 1283937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalByRefObject.NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_ServerIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerIdentity>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1283944, RefRangeEnd = 1283946, XrefRangeStart = 1283938, XrefRangeEnd = 1283944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarshalByRefObject.NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_ServerIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x0009DDE8 File Offset: 0x0009BFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283946, XrefRangeEnd = 1283952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ObjRef CreateObjRef(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByRefObject.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_New_ObjRef_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
			}
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x0009DE60 File Offset: 0x0009C060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283952, XrefRangeEnd = 1283958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object InitializeLifetimeService()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarshalByRefObject.NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0009DEC4 File Offset: 0x0009C0C4
		// Note: this type is marked as 'beforefieldinit'.
		static MarshalByRefObject()
		{
			Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MarshalByRefObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr);
			MarshalByRefObject.NativeFieldInfoPtr__identity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, "_identity");
			MarshalByRefObject.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, 100667356);
			MarshalByRefObject.NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_ServerIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, 100667357);
			MarshalByRefObject.NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_ServerIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, 100667358);
			MarshalByRefObject.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_New_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, 100667359);
			MarshalByRefObject.NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarshalByRefObject>.NativeClassPtr, 100667360);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0000215C File Offset: 0x0000035C
		public MarshalByRefObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x0009DF6C File Offset: 0x0009C16C
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x0009DFA0 File Offset: 0x0009C1A0
		public unsafe Object _identity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByRefObject.NativeFieldInfoPtr__identity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MarshalByRefObject.NativeFieldInfoPtr__identity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400180F RID: 6159
		private static readonly IntPtr NativeFieldInfoPtr__identity;

		// Token: 0x04001810 RID: 6160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001811 RID: 6161
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_ServerIdentity_0;

		// Token: 0x04001812 RID: 6162
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_ServerIdentity_0;

		// Token: 0x04001813 RID: 6163
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjRef_Public_Virtual_New_ObjRef_Type_0;

		// Token: 0x04001814 RID: 6164
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLifetimeService_Public_Virtual_New_Object_0;
	}
}
