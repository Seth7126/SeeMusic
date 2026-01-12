using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D9 RID: 217
	public class JsonContract : Object
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x00034D90 File Offset: 0x00032F90
		public unsafe Type UnderlyingType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_UnderlyingType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x00034DE8 File Offset: 0x00032FE8
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x00034E40 File Offset: 0x00033040
		public unsafe Type CreatedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_CreatedType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 890106, RefRangeEnd = 890117, XrefRangeStart = 890100, XrefRangeEnd = 890106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_CreatedType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00034E9C File Offset: 0x0003309C
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x00034EE8 File Offset: 0x000330E8
		public unsafe Nullable<bool> IsReference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00034F48 File Offset: 0x00033148
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x00034FA0 File Offset: 0x000331A0
		public unsafe JsonConverter Converter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00034FFC File Offset: 0x000331FC
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x00035054 File Offset: 0x00033254
		public unsafe JsonConverter InternalConverter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_InternalConverter_Public_get_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_InternalConverter_Internal_set_Void_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x000350B0 File Offset: 0x000332B0
		public unsafe IList<SerializationCallback> OnDeserializedCallbacks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890124, RefRangeEnd = 890126, XrefRangeStart = 890117, XrefRangeEnd = 890124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_OnDeserializedCallbacks_Public_get_IList_1_SerializationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<SerializationCallback>>(intPtr3) : null;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00035108 File Offset: 0x00033308
		public unsafe IList<SerializationCallback> OnDeserializingCallbacks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890133, RefRangeEnd = 890135, XrefRangeStart = 890126, XrefRangeEnd = 890133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_OnDeserializingCallbacks_Public_get_IList_1_SerializationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<SerializationCallback>>(intPtr3) : null;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00035160 File Offset: 0x00033360
		public unsafe IList<SerializationCallback> OnSerializedCallbacks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 890142, RefRangeEnd = 890144, XrefRangeStart = 890135, XrefRangeEnd = 890142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_OnSerializedCallbacks_Public_get_IList_1_SerializationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<SerializationCallback>>(intPtr3) : null;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x000351B8 File Offset: 0x000333B8
		public unsafe IList<SerializationCallback> OnSerializingCallbacks
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 890151, RefRangeEnd = 890155, XrefRangeStart = 890144, XrefRangeEnd = 890151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_OnSerializingCallbacks_Public_get_IList_1_SerializationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<SerializationCallback>>(intPtr3) : null;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00035210 File Offset: 0x00033410
		public unsafe IList<SerializationErrorCallback> OnErrorCallbacks
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 890162, RefRangeEnd = 890165, XrefRangeStart = 890155, XrefRangeEnd = 890162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_OnErrorCallbacks_Public_get_IList_1_SerializationErrorCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<SerializationErrorCallback>>(intPtr3) : null;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00035268 File Offset: 0x00033468
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x000352C0 File Offset: 0x000334C0
		public unsafe Func<Object> DefaultCreator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_DefaultCreator_Public_get_Func_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_DefaultCreator_Public_set_Void_Func_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0003531C File Offset: 0x0003351C
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0003536C File Offset: 0x0003356C
		public unsafe bool DefaultCreatorNonPublic
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 365639, RefRangeEnd = 365640, XrefRangeStart = 365639, XrefRangeEnd = 365640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_get_DefaultCreatorNonPublic_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_set_DefaultCreatorNonPublic_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000353C0 File Offset: 0x000335C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 890187, RefRangeEnd = 890190, XrefRangeStart = 890165, XrefRangeEnd = 890187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00035424 File Offset: 0x00033624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890204, RefRangeEnd = 890205, XrefRangeStart = 890190, XrefRangeEnd = 890204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnSerializing(Object o, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0003549C File Offset: 0x0003369C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890219, RefRangeEnd = 890220, XrefRangeStart = 890205, XrefRangeEnd = 890219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnSerialized(Object o, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_InvokeOnSerialized_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00035514 File Offset: 0x00033714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890234, RefRangeEnd = 890235, XrefRangeStart = 890220, XrefRangeEnd = 890234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnDeserializing(Object o, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0003558C File Offset: 0x0003378C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890249, RefRangeEnd = 890250, XrefRangeStart = 890235, XrefRangeEnd = 890249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnDeserialized(Object o, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00035604 File Offset: 0x00033804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890264, RefRangeEnd = 890265, XrefRangeStart = 890250, XrefRangeEnd = 890264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeOnError(Object o, StreamingContext context, ErrorContext errorContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_InvokeOnError_Internal_Void_Object_StreamingContext_ErrorContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00035694 File Offset: 0x00033894
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 890287, RefRangeEnd = 890291, XrefRangeStart = 890265, XrefRangeEnd = 890287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callbackMethodInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_CreateSerializationCallback_Internal_Static_SerializationCallback_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x000356F4 File Offset: 0x000338F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890313, RefRangeEnd = 890314, XrefRangeStart = 890291, XrefRangeEnd = 890313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callbackMethodInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.NativeMethodInfoPtr_CreateSerializationErrorCallback_Internal_Static_SerializationErrorCallback_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationErrorCallback>(intPtr3) : null;
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00035754 File Offset: 0x00033954
		// Note: this type is marked as 'beforefieldinit'.
		static JsonContract()
		{
			Il2CppClassPointerStore<JsonContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonContract>.NativeClassPtr);
			JsonContract.NativeFieldInfoPtr_IsNullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsNullable");
			JsonContract.NativeFieldInfoPtr_IsConvertable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsConvertable");
			JsonContract.NativeFieldInfoPtr_IsEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsEnum");
			JsonContract.NativeFieldInfoPtr_NonNullableUnderlyingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "NonNullableUnderlyingType");
			JsonContract.NativeFieldInfoPtr_InternalReadType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "InternalReadType");
			JsonContract.NativeFieldInfoPtr_ContractType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "ContractType");
			JsonContract.NativeFieldInfoPtr_IsReadOnlyOrFixedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsReadOnlyOrFixedSize");
			JsonContract.NativeFieldInfoPtr_IsSealed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsSealed");
			JsonContract.NativeFieldInfoPtr_IsInstantiable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "IsInstantiable");
			JsonContract.NativeFieldInfoPtr__onDeserializedCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_onDeserializedCallbacks");
			JsonContract.NativeFieldInfoPtr__onDeserializingCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_onDeserializingCallbacks");
			JsonContract.NativeFieldInfoPtr__onSerializedCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_onSerializedCallbacks");
			JsonContract.NativeFieldInfoPtr__onSerializingCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_onSerializingCallbacks");
			JsonContract.NativeFieldInfoPtr__onErrorCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_onErrorCallbacks");
			JsonContract.NativeFieldInfoPtr__createdType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "_createdType");
			JsonContract.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<UnderlyingType>k__BackingField");
			JsonContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<IsReference>k__BackingField");
			JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<Converter>k__BackingField");
			JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<InternalConverter>k__BackingField");
			JsonContract.NativeFieldInfoPtr_field_Private_Func_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<DefaultCreator>k__BackingField");
			JsonContract.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<DefaultCreatorNonPublic>k__BackingField");
			JsonContract.NativeMethodInfoPtr_get_UnderlyingType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664501);
			JsonContract.NativeMethodInfoPtr_get_CreatedType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664502);
			JsonContract.NativeMethodInfoPtr_set_CreatedType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664503);
			JsonContract.NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664504);
			JsonContract.NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664505);
			JsonContract.NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664506);
			JsonContract.NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664507);
			JsonContract.NativeMethodInfoPtr_get_InternalConverter_Public_get_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664508);
			JsonContract.NativeMethodInfoPtr_set_InternalConverter_Internal_set_Void_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664509);
			JsonContract.NativeMethodInfoPtr_get_OnDeserializedCallbacks_Public_get_IList_1_SerializationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664510);
			JsonContract.NativeMethodInfoPtr_get_OnDeserializingCallbacks_Public_get_IList_1_SerializationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664511);
			JsonContract.NativeMethodInfoPtr_get_OnSerializedCallbacks_Public_get_IList_1_SerializationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664512);
			JsonContract.NativeMethodInfoPtr_get_OnSerializingCallbacks_Public_get_IList_1_SerializationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664513);
			JsonContract.NativeMethodInfoPtr_get_OnErrorCallbacks_Public_get_IList_1_SerializationErrorCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664514);
			JsonContract.NativeMethodInfoPtr_get_DefaultCreator_Public_get_Func_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664515);
			JsonContract.NativeMethodInfoPtr_set_DefaultCreator_Public_set_Void_Func_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664516);
			JsonContract.NativeMethodInfoPtr_get_DefaultCreatorNonPublic_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664517);
			JsonContract.NativeMethodInfoPtr_set_DefaultCreatorNonPublic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664518);
			JsonContract.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664519);
			JsonContract.NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664520);
			JsonContract.NativeMethodInfoPtr_InvokeOnSerialized_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664521);
			JsonContract.NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664522);
			JsonContract.NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664523);
			JsonContract.NativeMethodInfoPtr_InvokeOnError_Internal_Void_Object_StreamingContext_ErrorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664524);
			JsonContract.NativeMethodInfoPtr_CreateSerializationCallback_Internal_Static_SerializationCallback_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664525);
			JsonContract.NativeMethodInfoPtr_CreateSerializationErrorCallback_Internal_Static_SerializationErrorCallback_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, 100664526);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00035B30 File Offset: 0x00033D30
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00035B58 File Offset: 0x00033D58
		public unsafe bool IsNullable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsNullable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsNullable)) = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00035B7C File Offset: 0x00033D7C
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00035BA4 File Offset: 0x00033DA4
		public unsafe bool IsConvertable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsConvertable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsConvertable)) = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00035BC8 File Offset: 0x00033DC8
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00035BF0 File Offset: 0x00033DF0
		public unsafe bool IsEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsEnum)) = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00035C14 File Offset: 0x00033E14
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00035C48 File Offset: 0x00033E48
		public unsafe Type NonNullableUnderlyingType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_NonNullableUnderlyingType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_NonNullableUnderlyingType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00035C70 File Offset: 0x00033E70
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00035C98 File Offset: 0x00033E98
		public unsafe ReadType InternalReadType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_InternalReadType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_InternalReadType)) = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00035CBC File Offset: 0x00033EBC
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00035CE4 File Offset: 0x00033EE4
		public unsafe JsonContractType ContractType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_ContractType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_ContractType)) = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00035D08 File Offset: 0x00033F08
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00035D30 File Offset: 0x00033F30
		public unsafe bool IsReadOnlyOrFixedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsReadOnlyOrFixedSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsReadOnlyOrFixedSize)) = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00035D54 File Offset: 0x00033F54
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x00035D7C File Offset: 0x00033F7C
		public unsafe bool IsSealed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsSealed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsSealed)) = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00035DA0 File Offset: 0x00033FA0
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x00035DC8 File Offset: 0x00033FC8
		public unsafe bool IsInstantiable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsInstantiable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_IsInstantiable)) = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00035DEC File Offset: 0x00033FEC
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00035E20 File Offset: 0x00034020
		public unsafe List<SerializationCallback> _onDeserializedCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onDeserializedCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SerializationCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onDeserializedCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00035E48 File Offset: 0x00034048
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00035E7C File Offset: 0x0003407C
		public unsafe List<SerializationCallback> _onDeserializingCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onDeserializingCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SerializationCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onDeserializingCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00035EA4 File Offset: 0x000340A4
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00035ED8 File Offset: 0x000340D8
		public unsafe List<SerializationCallback> _onSerializedCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onSerializedCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SerializationCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onSerializedCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00035F00 File Offset: 0x00034100
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00035F34 File Offset: 0x00034134
		public unsafe List<SerializationCallback> _onSerializingCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onSerializingCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SerializationCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onSerializingCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00035F5C File Offset: 0x0003415C
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x00035F90 File Offset: 0x00034190
		public unsafe List<SerializationErrorCallback> _onErrorCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onErrorCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SerializationErrorCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__onErrorCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00035FB8 File Offset: 0x000341B8
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00035FEC File Offset: 0x000341EC
		public unsafe Type _createdType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__createdType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr__createdType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00036014 File Offset: 0x00034214
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00036048 File Offset: 0x00034248
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x00036070 File Offset: 0x00034270
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x000360A2 File Offset: 0x000342A2
		public Nullable<bool> field_Private_Nullable_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x000360D8 File Offset: 0x000342D8
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0003610C File Offset: 0x0003430C
		public unsafe JsonConverter field_Private_JsonConverter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00036134 File Offset: 0x00034334
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x00036168 File Offset: 0x00034368
		public unsafe JsonConverter field_Private_JsonConverter_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_JsonConverter_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00036190 File Offset: 0x00034390
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x000361C4 File Offset: 0x000343C4
		public unsafe Func<Object> field_Private_Func_1_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Func_1_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Func_1_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x000361EC File Offset: 0x000343EC
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00036214 File Offset: 0x00034414
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeFieldInfoPtr_IsNullable;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeFieldInfoPtr_IsConvertable;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeFieldInfoPtr_IsEnum;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeFieldInfoPtr_NonNullableUnderlyingType;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeFieldInfoPtr_InternalReadType;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeFieldInfoPtr_ContractType;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeFieldInfoPtr_IsReadOnlyOrFixedSize;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeFieldInfoPtr_IsSealed;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeFieldInfoPtr_IsInstantiable;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeFieldInfoPtr__onDeserializedCallbacks;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeFieldInfoPtr__onDeserializingCallbacks;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeFieldInfoPtr__onSerializedCallbacks;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeFieldInfoPtr__onSerializingCallbacks;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeFieldInfoPtr__onErrorCallbacks;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeFieldInfoPtr__createdType;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonConverter_0;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonConverter_1;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Func_1_Object_0;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingType_Public_get_Type_0;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatedType_Public_get_Type_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr_set_CreatedType_Public_set_Void_Type_0;

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReference_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr_set_IsReference_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr_get_Converter_Public_get_JsonConverter_0;

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeMethodInfoPtr_set_Converter_Public_set_Void_JsonConverter_0;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalConverter_Public_get_JsonConverter_0;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeMethodInfoPtr_set_InternalConverter_Internal_set_Void_JsonConverter_0;

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeMethodInfoPtr_get_OnDeserializedCallbacks_Public_get_IList_1_SerializationCallback_0;

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeMethodInfoPtr_get_OnDeserializingCallbacks_Public_get_IList_1_SerializationCallback_0;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeMethodInfoPtr_get_OnSerializedCallbacks_Public_get_IList_1_SerializationCallback_0;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeMethodInfoPtr_get_OnSerializingCallbacks_Public_get_IList_1_SerializationCallback_0;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeMethodInfoPtr_get_OnErrorCallbacks_Public_get_IList_1_SerializationErrorCallback_0;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultCreator_Public_get_Func_1_Object_0;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultCreator_Public_set_Void_Func_1_Object_0;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultCreatorNonPublic_Public_get_Boolean_0;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultCreatorNonPublic_Public_set_Void_Boolean_0;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnSerializing_Internal_Void_Object_StreamingContext_0;

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnSerialized_Internal_Void_Object_StreamingContext_0;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnDeserializing_Internal_Void_Object_StreamingContext_0;

		// Token: 0x04000784 RID: 1924
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnDeserialized_Internal_Void_Object_StreamingContext_0;

		// Token: 0x04000785 RID: 1925
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnError_Internal_Void_Object_StreamingContext_ErrorContext_0;

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeMethodInfoPtr_CreateSerializationCallback_Internal_Static_SerializationCallback_MethodInfo_0;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeMethodInfoPtr_CreateSerializationErrorCallback_Internal_Static_SerializationErrorCallback_MethodInfo_0;

		// Token: 0x020000DA RID: 218
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonContract/<>c__DisplayClass57_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique : Object
		{
			// Token: 0x060009E4 RID: 2532 RVA: 0x00036238 File Offset: 0x00034438
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009E5 RID: 2533 RVA: 0x00036284 File Offset: 0x00034484
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890080, XrefRangeEnd = 890089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CreateSerializationCallback_b__0(Object o, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeMethodInfoPtr__CreateSerializationCallback_b__0_Internal_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009E6 RID: 2534 RVA: 0x000362FC File Offset: 0x000344FC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique()
			{
				Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<>c__DisplayClass57_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr);
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeFieldInfoPtr_callbackMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr, "callbackMethodInfo");
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr, 100664527);
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeMethodInfoPtr__CreateSerializationCallback_b__0_Internal_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique>.NativeClassPtr, 100664528);
			}

			// Token: 0x060009E7 RID: 2535 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00036364 File Offset: 0x00034564
			// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00036398 File Offset: 0x00034598
			public unsafe MethodInfo callbackMethodInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeFieldInfoPtr_callbackMethodInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStUnique.NativeFieldInfoPtr_callbackMethodInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000788 RID: 1928
			private static readonly IntPtr NativeFieldInfoPtr_callbackMethodInfo;

			// Token: 0x04000789 RID: 1929
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400078A RID: 1930
			private static readonly IntPtr NativeMethodInfoPtr__CreateSerializationCallback_b__0_Internal_Void_Object_StreamingContext_0;
		}

		// Token: 0x020000DB RID: 219
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonContract/<>c__DisplayClass58_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique : Object
		{
			// Token: 0x060009EA RID: 2538 RVA: 0x000363C0 File Offset: 0x000345C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009EB RID: 2539 RVA: 0x0003640C File Offset: 0x0003460C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890089, XrefRangeEnd = 890100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CreateSerializationErrorCallback_b__0(Object o, StreamingContext context, ErrorContext econtext)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(econtext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeMethodInfoPtr__CreateSerializationErrorCallback_b__0_Internal_Void_Object_StreamingContext_ErrorContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009EC RID: 2540 RVA: 0x0003649C File Offset: 0x0003469C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique()
			{
				Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonContract>.NativeClassPtr, "<>c__DisplayClass58_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr);
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeFieldInfoPtr_callbackMethodInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr, "callbackMethodInfo");
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr, 100664529);
				JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeMethodInfoPtr__CreateSerializationErrorCallback_b__0_Internal_Void_Object_StreamingContext_ErrorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique>.NativeClassPtr, 100664530);
			}

			// Token: 0x060009ED RID: 2541 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x060009EE RID: 2542 RVA: 0x00036504 File Offset: 0x00034704
			// (set) Token: 0x060009EF RID: 2543 RVA: 0x00036538 File Offset: 0x00034738
			public unsafe MethodInfo callbackMethodInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeFieldInfoPtr_callbackMethodInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonContract.ObjectCompilerGeneratedNPrivateSealedMecaVooVoObcoStecErUnique.NativeFieldInfoPtr_callbackMethodInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400078B RID: 1931
			private static readonly IntPtr NativeFieldInfoPtr_callbackMethodInfo;

			// Token: 0x0400078C RID: 1932
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400078D RID: 1933
			private static readonly IntPtr NativeMethodInfoPtr__CreateSerializationErrorCallback_b__0_Internal_Void_Object_StreamingContext_ErrorContext_0;
		}
	}
}
