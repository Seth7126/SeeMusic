using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D7 RID: 1239
	[Serializable]
	public sealed class StreamingContext : ValueType
	{
		// Token: 0x06003C40 RID: 15424 RVA: 0x0014BF64 File Offset: 0x0014A164
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329430, RefRangeEnd = 1329432, XrefRangeStart = 1329429, XrefRangeEnd = 1329430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamingContext(StreamingContextStates state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x0014BFC8 File Offset: 0x0014A1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329432, XrefRangeEnd = 1329433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamingContext(StreamingContextStates state, Object additional)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additional);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003C42 RID: 15426 RVA: 0x0014C044 File Offset: 0x0014A244
		public unsafe Object Context
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr_get_Context_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x0014C0A0 File Offset: 0x0014A2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329433, XrefRangeEnd = 1329438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x0014C10C File Offset: 0x0014A30C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003C45 RID: 15429 RVA: 0x0014C164 File Offset: 0x0014A364
		public unsafe StreamingContextStates State
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingContext.NativeMethodInfoPtr_get_State_Public_get_StreamingContextStates_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x0014C1BC File Offset: 0x0014A3BC
		// Note: this type is marked as 'beforefieldinit'.
		static StreamingContext()
		{
			Il2CppClassPointerStore<StreamingContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "StreamingContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr);
			StreamingContext.NativeFieldInfoPtr_m_additionalContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, "m_additionalContext");
			StreamingContext.NativeFieldInfoPtr_m_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, "m_state");
			StreamingContext.NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671605);
			StreamingContext.NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671606);
			StreamingContext.NativeMethodInfoPtr_get_Context_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671607);
			StreamingContext.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671608);
			StreamingContext.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671609);
			StreamingContext.NativeMethodInfoPtr_get_State_Public_get_StreamingContextStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, 100671610);
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x00007B0B File Offset: 0x00005D0B
		public StreamingContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x0014C28C File Offset: 0x0014A48C
		public StreamingContext()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr))
		{
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x0014C2A0 File Offset: 0x0014A4A0
		// (set) Token: 0x06003C4A RID: 15434 RVA: 0x0014C2D4 File Offset: 0x0014A4D4
		public unsafe Object m_additionalContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingContext.NativeFieldInfoPtr_m_additionalContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingContext.NativeFieldInfoPtr_m_additionalContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003C4B RID: 15435 RVA: 0x0014C2FC File Offset: 0x0014A4FC
		// (set) Token: 0x06003C4C RID: 15436 RVA: 0x0014C324 File Offset: 0x0014A524
		public unsafe StreamingContextStates m_state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingContext.NativeFieldInfoPtr_m_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamingContext.NativeFieldInfoPtr_m_state)) = value;
			}
		}

		// Token: 0x040032F0 RID: 13040
		private static readonly IntPtr NativeFieldInfoPtr_m_additionalContext;

		// Token: 0x040032F1 RID: 13041
		private static readonly IntPtr NativeFieldInfoPtr_m_state;

		// Token: 0x040032F2 RID: 13042
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_0;

		// Token: 0x040032F3 RID: 13043
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StreamingContextStates_Object_0;

		// Token: 0x040032F4 RID: 13044
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_get_Object_0;

		// Token: 0x040032F5 RID: 13045
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040032F6 RID: 13046
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040032F7 RID: 13047
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_get_StreamingContextStates_0;
	}
}
