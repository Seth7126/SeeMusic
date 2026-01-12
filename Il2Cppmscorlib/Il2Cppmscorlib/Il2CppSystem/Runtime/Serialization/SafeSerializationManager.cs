using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004CF RID: 1231
	[Serializable]
	public sealed class SafeSerializationManager : Object
	{
		// Token: 0x06003BBD RID: 15293 RVA: 0x001493C4 File Offset: 0x001475C4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeSerializationManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x00149410 File Offset: 0x00147610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328283, XrefRangeEnd = 1328317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SafeSerializationManager(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x00149490 File Offset: 0x00147690
		public unsafe bool IsActive
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287072, RefRangeEnd = 1287073, XrefRangeStart = 1287072, XrefRangeEnd = 1287073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_get_IsActive_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x001494E0 File Offset: 0x001476E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328348, RefRangeEnd = 1328349, XrefRangeStart = 1328317, XrefRangeEnd = 1328348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteSerialization(Object serializedObject, SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializedObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_CompleteSerialization_Internal_Void_Object_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x00149570 File Offset: 0x00147770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328375, RefRangeEnd = 1328376, XrefRangeStart = 1328349, XrefRangeEnd = 1328375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteDeserialization(Object deserializedObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deserializedObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_CompleteDeserialization_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x001495CC File Offset: 0x001477CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328376, XrefRangeEnd = 1328385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x00149644 File Offset: 0x00147844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328385, XrefRangeEnd = 1328418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object System_Runtime_Serialization_IObjectReference_GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_System_Runtime_Serialization_IObjectReference_GetRealObject_Private_Virtual_Final_New_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x001496B8 File Offset: 0x001478B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328418, XrefRangeEnd = 1328425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SafeSerializationManager.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x00149718 File Offset: 0x00147918
		// Note: this type is marked as 'beforefieldinit'.
		static SafeSerializationManager()
		{
			Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SafeSerializationManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr);
			SafeSerializationManager.NativeFieldInfoPtr_m_serializedStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "m_serializedStates");
			SafeSerializationManager.NativeFieldInfoPtr_m_savedSerializationInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "m_savedSerializationInfo");
			SafeSerializationManager.NativeFieldInfoPtr_m_realObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "m_realObject");
			SafeSerializationManager.NativeFieldInfoPtr_m_realType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "m_realType");
			SafeSerializationManager.NativeFieldInfoPtr_SerializeObjectState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "SerializeObjectState");
			SafeSerializationManager.NativeFieldInfoPtr_RealTypeSerializationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, "RealTypeSerializationName");
			SafeSerializationManager.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671538);
			SafeSerializationManager.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671539);
			SafeSerializationManager.NativeMethodInfoPtr_get_IsActive_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671540);
			SafeSerializationManager.NativeMethodInfoPtr_CompleteSerialization_Internal_Void_Object_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671541);
			SafeSerializationManager.NativeMethodInfoPtr_CompleteDeserialization_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671542);
			SafeSerializationManager.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671543);
			SafeSerializationManager.NativeMethodInfoPtr_System_Runtime_Serialization_IObjectReference_GetRealObject_Private_Virtual_Final_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671544);
			SafeSerializationManager.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SafeSerializationManager>.NativeClassPtr, 100671545);
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x0000215C File Offset: 0x0000035C
		public SafeSerializationManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x00149860 File Offset: 0x00147A60
		// (set) Token: 0x06003BC8 RID: 15304 RVA: 0x00149894 File Offset: 0x00147A94
		public unsafe IList<Object> m_serializedStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_serializedStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_serializedStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x001498BC File Offset: 0x00147ABC
		// (set) Token: 0x06003BCA RID: 15306 RVA: 0x001498F0 File Offset: 0x00147AF0
		public unsafe SerializationInfo m_savedSerializationInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_savedSerializationInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_savedSerializationInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003BCB RID: 15307 RVA: 0x00149918 File Offset: 0x00147B18
		// (set) Token: 0x06003BCC RID: 15308 RVA: 0x0014994C File Offset: 0x00147B4C
		public unsafe Object m_realObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_realObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_realObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003BCD RID: 15309 RVA: 0x00149974 File Offset: 0x00147B74
		// (set) Token: 0x06003BCE RID: 15310 RVA: 0x001499A8 File Offset: 0x00147BA8
		public unsafe RuntimeType m_realType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_realType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_m_realType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003BCF RID: 15311 RVA: 0x001499D0 File Offset: 0x00147BD0
		// (set) Token: 0x06003BD0 RID: 15312 RVA: 0x00149A04 File Offset: 0x00147C04
		public unsafe EventHandler<SafeSerializationEventArgs> SerializeObjectState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_SerializeObjectState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<SafeSerializationEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SafeSerializationManager.NativeFieldInfoPtr_SerializeObjectState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06003BD1 RID: 15313 RVA: 0x00149A2C File Offset: 0x00147C2C
		// (set) Token: 0x06003BD2 RID: 15314 RVA: 0x00149A4C File Offset: 0x00147C4C
		public unsafe static string RealTypeSerializationName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SafeSerializationManager.NativeFieldInfoPtr_RealTypeSerializationName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SafeSerializationManager.NativeFieldInfoPtr_RealTypeSerializationName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003295 RID: 12949
		private static readonly IntPtr NativeFieldInfoPtr_m_serializedStates;

		// Token: 0x04003296 RID: 12950
		private static readonly IntPtr NativeFieldInfoPtr_m_savedSerializationInfo;

		// Token: 0x04003297 RID: 12951
		private static readonly IntPtr NativeFieldInfoPtr_m_realObject;

		// Token: 0x04003298 RID: 12952
		private static readonly IntPtr NativeFieldInfoPtr_m_realType;

		// Token: 0x04003299 RID: 12953
		private static readonly IntPtr NativeFieldInfoPtr_SerializeObjectState;

		// Token: 0x0400329A RID: 12954
		private static readonly IntPtr NativeFieldInfoPtr_RealTypeSerializationName;

		// Token: 0x0400329B RID: 12955
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400329C RID: 12956
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400329D RID: 12957
		private static readonly IntPtr NativeMethodInfoPtr_get_IsActive_Internal_get_Boolean_0;

		// Token: 0x0400329E RID: 12958
		private static readonly IntPtr NativeMethodInfoPtr_CompleteSerialization_Internal_Void_Object_SerializationInfo_StreamingContext_0;

		// Token: 0x0400329F RID: 12959
		private static readonly IntPtr NativeMethodInfoPtr_CompleteDeserialization_Internal_Void_Object_0;

		// Token: 0x040032A0 RID: 12960
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040032A1 RID: 12961
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IObjectReference_GetRealObject_Private_Virtual_Final_New_Object_StreamingContext_0;

		// Token: 0x040032A2 RID: 12962
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;
	}
}
