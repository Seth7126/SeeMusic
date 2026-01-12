using System;
using Function.Graph;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Function.Services
{
	// Token: 0x02000028 RID: 40
	public sealed class PredictionService : Object
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00006CBC File Offset: 0x00004EBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1142079, RefRangeEnd = 1142080, XrefRangeStart = 1142063, XrefRangeEnd = 1142079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Prediction> Create(string tag, Dictionary<string, Object> inputs = null, bool rawOutputs = false, Nullable<int> dataUrlLimit = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rawOutputs;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataUrlLimit);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.NativeMethodInfoPtr_Create_Public_Task_1_Prediction_String_Dictionary_2_String_Object_Boolean_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Prediction>>(intPtr3) : null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006D6C File Offset: 0x00004F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142080, XrefRangeEnd = 1142095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Object> ToObject(Value value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.NativeMethodInfoPtr_ToObject_Public_Task_1_Object_Value_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006DDC File Offset: 0x00004FDC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1142114, RefRangeEnd = 1142121, XrefRangeStart = 1142095, XrefRangeEnd = 1142114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Value> ToValue(Object value, string name, Nullable<Dtype> type = null, Il2CppStructArray<int> shape = null, int minUploadSize = 4096, string key = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minUploadSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.NativeMethodInfoPtr_ToValue_Public_Task_1_Value_Object_String_Nullable_1_Dtype_Il2CppStructArray_1_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006EBC File Offset: 0x000050BC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictionService(IGraphClient client, StorageService storage)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(storage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_StorageService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006F38 File Offset: 0x00005138
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1142126, RefRangeEnd = 1142129, XrefRangeStart = 1142121, XrefRangeEnd = 1142126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream ToStream(string data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.NativeMethodInfoPtr_ToStream_Private_Static_Stream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006F98 File Offset: 0x00005198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1142141, RefRangeEnd = 1142143, XrefRangeStart = 1142129, XrefRangeEnd = 1142141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream ToStream<T>(Il2CppArrayBase<T> data) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.MethodInfoStoreGeneric_ToStream_Private_Static_Stream_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006FF8 File Offset: 0x000051F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1142146, RefRangeEnd = 1142149, XrefRangeStart = 1142143, XrefRangeEnd = 1142146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ToArray<T>(MemoryStream stream) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.MethodInfoStoreGeneric_ToArray_Private_Static_Il2CppArrayBase_1_T_MemoryStream_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000704C File Offset: 0x0000524C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1142149, RefRangeEnd = 1142152, XrefRangeStart = 1142149, XrefRangeEnd = 1142149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T ToScalar<T>(MemoryStream stream) where T : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.MethodInfoStoreGeneric_ToScalar_Private_Static_T_MemoryStream_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000070A4 File Offset: 0x000052A4
		// Note: this type is marked as 'beforefieldinit'.
		static PredictionService()
		{
			Il2CppClassPointerStore<PredictionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Services", "PredictionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService>.NativeClassPtr);
			PredictionService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "client");
			PredictionService.NativeFieldInfoPtr_storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "storage");
			PredictionService.NativeFieldInfoPtr_Fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "Fields");
			PredictionService.NativeMethodInfoPtr_Create_Public_Task_1_Prediction_String_Dictionary_2_String_Object_Boolean_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663356);
			PredictionService.NativeMethodInfoPtr_ToObject_Public_Task_1_Object_Value_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663357);
			PredictionService.NativeMethodInfoPtr_ToValue_Public_Task_1_Value_Object_String_Nullable_1_Dtype_Il2CppStructArray_1_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663358);
			PredictionService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_StorageService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663359);
			PredictionService.NativeMethodInfoPtr_ToStream_Private_Static_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663360);
			PredictionService.NativeMethodInfoPtr_ToStream_Private_Static_Stream_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663361);
			PredictionService.NativeMethodInfoPtr_ToArray_Private_Static_Il2CppArrayBase_1_T_MemoryStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663362);
			PredictionService.NativeMethodInfoPtr_ToScalar_Private_Static_T_MemoryStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, 100663363);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000025B8 File Offset: 0x000007B8
		public PredictionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000071B0 File Offset: 0x000053B0
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000071E4 File Offset: 0x000053E4
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000720C File Offset: 0x0000540C
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00007240 File Offset: 0x00005440
		public unsafe StorageService storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.NativeFieldInfoPtr_storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StorageService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.NativeFieldInfoPtr_storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00007268 File Offset: 0x00005468
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00007288 File Offset: 0x00005488
		public unsafe static string Fields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredictionService.NativeFieldInfoPtr_Fields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredictionService.NativeFieldInfoPtr_Fields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_storage;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_Fields;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Task_1_Prediction_String_Dictionary_2_String_Object_Boolean_Nullable_1_Int32_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_ToObject_Public_Task_1_Object_Value_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Task_1_Value_Object_String_Nullable_1_Dtype_Il2CppStructArray_1_Int32_Int32_String_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_StorageService_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_ToStream_Private_Static_Stream_String_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_ToStream_Private_Static_Stream_Il2CppArrayBase_1_T_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Private_Static_Il2CppArrayBase_1_T_MemoryStream_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_ToScalar_Private_Static_T_MemoryStream_0;

		// Token: 0x02000029 RID: 41
		public sealed class CreatePredictionInput : Object
		{
			// Token: 0x0600016F RID: 367 RVA: 0x000072A0 File Offset: 0x000054A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreatePredictionInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.CreatePredictionInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000072EC File Offset: 0x000054EC
			// Note: this type is marked as 'beforefieldinit'.
			static CreatePredictionInput()
			{
				Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "CreatePredictionInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr);
				PredictionService.CreatePredictionInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr, "tag");
				PredictionService.CreatePredictionInput.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr, "client");
				PredictionService.CreatePredictionInput.NativeFieldInfoPtr_inputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr, "inputs");
				PredictionService.CreatePredictionInput.NativeFieldInfoPtr_dataUrlLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr, "dataUrlLimit");
				PredictionService.CreatePredictionInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.CreatePredictionInput>.NativeClassPtr, 100663364);
			}

			// Token: 0x06000171 RID: 369 RVA: 0x000025B8 File Offset: 0x000007B8
			public CreatePredictionInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000172 RID: 370 RVA: 0x0000737C File Offset: 0x0000557C
			// (set) Token: 0x06000173 RID: 371 RVA: 0x000073A5 File Offset: 0x000055A5
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000174 RID: 372 RVA: 0x000073CC File Offset: 0x000055CC
			// (set) Token: 0x06000175 RID: 373 RVA: 0x000073F5 File Offset: 0x000055F5
			public unsafe string client
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_client);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_client), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000176 RID: 374 RVA: 0x0000741C File Offset: 0x0000561C
			// (set) Token: 0x06000177 RID: 375 RVA: 0x00007450 File Offset: 0x00005650
			public unsafe Il2CppReferenceArray<PredictionService.ValueInput> inputs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_inputs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PredictionService.ValueInput>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_inputs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000178 RID: 376 RVA: 0x00007478 File Offset: 0x00005678
			// (set) Token: 0x06000179 RID: 377 RVA: 0x000074AC File Offset: 0x000056AC
			public unsafe Nullable<int> dataUrlLimit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_dataUrlLimit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.CreatePredictionInput.NativeFieldInfoPtr_dataUrlLimit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr_client;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeFieldInfoPtr_inputs;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeFieldInfoPtr_dataUrlLimit;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002A RID: 42
		public sealed class ValueInput : Value
		{
			// Token: 0x0600017A RID: 378 RVA: 0x000074D4 File Offset: 0x000056D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService.ValueInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ValueInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00007520 File Offset: 0x00005720
			// Note: this type is marked as 'beforefieldinit'.
			static ValueInput()
			{
				Il2CppClassPointerStore<PredictionService.ValueInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "ValueInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService.ValueInput>.NativeClassPtr);
				PredictionService.ValueInput.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ValueInput>.NativeClassPtr, "name");
				PredictionService.ValueInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ValueInput>.NativeClassPtr, 100663365);
			}

			// Token: 0x0600017C RID: 380 RVA: 0x00007573 File Offset: 0x00005773
			public ValueInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600017D RID: 381 RVA: 0x0000757C File Offset: 0x0000577C
			// (set) Token: 0x0600017E RID: 382 RVA: 0x000075A5 File Offset: 0x000057A5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ValueInput.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ValueInput.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("Function.Services.PredictionService/<>c__DisplayClass0_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique : Object
		{
			// Token: 0x0600017F RID: 383 RVA: 0x000075CC File Offset: 0x000057CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000180 RID: 384 RVA: 0x00007618 File Offset: 0x00005818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140907, XrefRangeEnd = 1140922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<PredictionService.ValueInput> _Create_b__0(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__Create_b__0_Internal_Task_1_ValueInput_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<PredictionService.ValueInput>>(intPtr3) : null;
				}
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00007688 File Offset: 0x00005888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140922, XrefRangeEnd = 1140937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<Object> _Create_b__1(Object r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__Create_b__1_Internal_Task_1_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x06000182 RID: 386 RVA: 0x000076F8 File Offset: 0x000058F8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique()
			{
				Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr);
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_field_Public_PredictionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, "<>4__this");
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, "key");
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_rawOutputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, "rawOutputs");
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, 100663366);
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__Create_b__0_Internal_Task_1_ValueInput_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, 100663367);
				PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeMethodInfoPtr__Create_b__1_Internal_Task_1_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, 100663368);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x06000184 RID: 388 RVA: 0x0000779C File Offset: 0x0000599C
			// (set) Token: 0x06000185 RID: 389 RVA: 0x000077D0 File Offset: 0x000059D0
			public unsafe PredictionService field_Public_PredictionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_field_Public_PredictionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_field_Public_PredictionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06000186 RID: 390 RVA: 0x000077F8 File Offset: 0x000059F8
			// (set) Token: 0x06000187 RID: 391 RVA: 0x00007821 File Offset: 0x00005A21
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000188 RID: 392 RVA: 0x00007848 File Offset: 0x00005A48
			// (set) Token: 0x06000189 RID: 393 RVA: 0x00007870 File Offset: 0x00005A70
			public unsafe bool rawOutputs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_rawOutputs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.NativeFieldInfoPtr_rawOutputs)) = value;
				}
			}

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictionService_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeFieldInfoPtr_rawOutputs;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__0_Internal_Task_1_ValueInput_KeyValuePair_2_String_Object_0;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeMethodInfoPtr__Create_b__1_Internal_Task_1_Object_Object_0;

			// Token: 0x0200002C RID: 44
			[ObfuscatedName("Function.Services.PredictionService/<>c__DisplayClass0_0/<<Create>b__0>d")]
			public sealed class __Create_b__0_d : ValueType
			{
				// Token: 0x0600018A RID: 394 RVA: 0x00007894 File Offset: 0x00005A94
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140829, XrefRangeEnd = 1140858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600018B RID: 395 RVA: 0x000078DC File Offset: 0x00005ADC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140858, XrefRangeEnd = 1140864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600018C RID: 396 RVA: 0x0000793C File Offset: 0x00005B3C
				// Note: this type is marked as 'beforefieldinit'.
				static __Create_b__0_d()
				{
					Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, "<<Create>b__0>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr);
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "<>1__state");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "<>t__builder");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_pair = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "pair");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "<>4__this");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr__name_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "<name>5__2");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, "<>u__1");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, 100663369);
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr, 100663370);
				}

				// Token: 0x0600018D RID: 397 RVA: 0x00002F9B File Offset: 0x0000119B
				public __Create_b__0_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600018E RID: 398 RVA: 0x00007A07 File Offset: 0x00005C07
				public __Create_b__0_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d>.NativeClassPtr))
				{
				}

				// Token: 0x1700007B RID: 123
				// (get) Token: 0x0600018F RID: 399 RVA: 0x00007A1C File Offset: 0x00005C1C
				// (set) Token: 0x06000190 RID: 400 RVA: 0x00007A44 File Offset: 0x00005C44
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x1700007C RID: 124
				// (get) Token: 0x06000191 RID: 401 RVA: 0x00007A68 File Offset: 0x00005C68
				// (set) Token: 0x06000192 RID: 402 RVA: 0x00007A9C File Offset: 0x00005C9C
				public unsafe AsyncTaskMethodBuilder<PredictionService.ValueInput> __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___t__builder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<PredictionService.ValueInput>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700007D RID: 125
				// (get) Token: 0x06000193 RID: 403 RVA: 0x00007AC4 File Offset: 0x00005CC4
				// (set) Token: 0x06000194 RID: 404 RVA: 0x00007AF8 File Offset: 0x00005CF8
				public unsafe KeyValuePair<string, Object> pair
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_pair);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyValuePair<string, Object>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_pair), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700007E RID: 126
				// (get) Token: 0x06000195 RID: 405 RVA: 0x00007B20 File Offset: 0x00005D20
				// (set) Token: 0x06000196 RID: 406 RVA: 0x00007B54 File Offset: 0x00005D54
				public unsafe PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700007F RID: 127
				// (get) Token: 0x06000197 RID: 407 RVA: 0x00007B7C File Offset: 0x00005D7C
				// (set) Token: 0x06000198 RID: 408 RVA: 0x00007BA5 File Offset: 0x00005DA5
				public unsafe string _name_5__2
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr__name_5__2);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr__name_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000080 RID: 128
				// (get) Token: 0x06000199 RID: 409 RVA: 0x00007BCC File Offset: 0x00005DCC
				// (set) Token: 0x0600019A RID: 410 RVA: 0x00007C00 File Offset: 0x00005E00
				public unsafe TaskAwaiter<Value> __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___u__1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__0_d.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040000E9 RID: 233
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x040000EA RID: 234
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x040000EB RID: 235
				private static readonly IntPtr NativeFieldInfoPtr_pair;

				// Token: 0x040000EC RID: 236
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0;

				// Token: 0x040000ED RID: 237
				private static readonly IntPtr NativeFieldInfoPtr__name_5__2;

				// Token: 0x040000EE RID: 238
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x040000EF RID: 239
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x040000F0 RID: 240
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}

			// Token: 0x0200002D RID: 45
			[ObfuscatedName("Function.Services.PredictionService/<>c__DisplayClass0_0/<<Create>b__1>d")]
			public sealed class __Create_b__1_d : ValueType
			{
				// Token: 0x0600019B RID: 411 RVA: 0x00007C28 File Offset: 0x00005E28
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140864, XrefRangeEnd = 1140901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600019C RID: 412 RVA: 0x00007C70 File Offset: 0x00005E70
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140901, XrefRangeEnd = 1140907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x0600019D RID: 413 RVA: 0x00007CD0 File Offset: 0x00005ED0
				// Note: this type is marked as 'beforefieldinit'.
				static __Create_b__1_d()
				{
					Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>.NativeClassPtr, "<<Create>b__1>d");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr);
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, "<>1__state");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, "<>t__builder");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_r = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, "r");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, "<>4__this");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, "<>u__1");
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, 100663371);
					PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr, 100663372);
				}

				// Token: 0x0600019E RID: 414 RVA: 0x00002F9B File Offset: 0x0000119B
				public __Create_b__1_d(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600019F RID: 415 RVA: 0x00007D87 File Offset: 0x00005F87
				public __Create_b__1_d()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d>.NativeClassPtr))
				{
				}

				// Token: 0x17000081 RID: 129
				// (get) Token: 0x060001A0 RID: 416 RVA: 0x00007D9C File Offset: 0x00005F9C
				// (set) Token: 0x060001A1 RID: 417 RVA: 0x00007DC4 File Offset: 0x00005FC4
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x17000082 RID: 130
				// (get) Token: 0x060001A2 RID: 418 RVA: 0x00007DE8 File Offset: 0x00005FE8
				// (set) Token: 0x060001A3 RID: 419 RVA: 0x00007E1C File Offset: 0x0000601C
				public unsafe AsyncTaskMethodBuilder<Object> __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___t__builder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Object>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000083 RID: 131
				// (get) Token: 0x060001A4 RID: 420 RVA: 0x00007E44 File Offset: 0x00006044
				// (set) Token: 0x060001A5 RID: 421 RVA: 0x00007E78 File Offset: 0x00006078
				public unsafe Object r
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_r);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_r), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000084 RID: 132
				// (get) Token: 0x060001A6 RID: 422 RVA: 0x00007EA0 File Offset: 0x000060A0
				// (set) Token: 0x060001A7 RID: 423 RVA: 0x00007ED4 File Offset: 0x000060D4
				public unsafe PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000085 RID: 133
				// (get) Token: 0x060001A8 RID: 424 RVA: 0x00007EFC File Offset: 0x000060FC
				// (set) Token: 0x060001A9 RID: 425 RVA: 0x00007F30 File Offset: 0x00006130
				public unsafe TaskAwaiter<Object> __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___u__1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Object>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique.__Create_b__1_d.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040000F1 RID: 241
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x040000F2 RID: 242
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x040000F3 RID: 243
				private static readonly IntPtr NativeFieldInfoPtr_r;

				// Token: 0x040000F4 RID: 244
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique_0;

				// Token: 0x040000F5 RID: 245
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x040000F6 RID: 246
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x040000F7 RID: 247
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}
		}

		// Token: 0x0200002E RID: 46
		[ObfuscatedName("Function.Services.PredictionService/<Create>d__0")]
		public sealed class _Create_d__0 : ValueType
		{
			// Token: 0x060001AA RID: 426 RVA: 0x00007F58 File Offset: 0x00006158
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140937, XrefRangeEnd = 1141057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._Create_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AB RID: 427 RVA: 0x00007FA0 File Offset: 0x000061A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1141057, XrefRangeEnd = 1141063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._Create_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001AC RID: 428 RVA: 0x00008000 File Offset: 0x00006200
			// Note: this type is marked as 'beforefieldinit'.
			static _Create_d__0()
			{
				Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "<Create>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr);
				PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>1__state");
				PredictionService._Create_d__0.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>t__builder");
				PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_PredictionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>4__this");
				PredictionService._Create_d__0.NativeFieldInfoPtr_rawOutputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "rawOutputs");
				PredictionService._Create_d__0.NativeFieldInfoPtr_inputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "inputs");
				PredictionService._Create_d__0.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "tag");
				PredictionService._Create_d__0.NativeFieldInfoPtr_dataUrlLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "dataUrlLimit");
				PredictionService._Create_d__0.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>8__1");
				PredictionService._Create_d__0.NativeFieldInfoPtr__prediction_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<prediction>5__2");
				PredictionService._Create_d__0.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>u__1");
				PredictionService._Create_d__0.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>u__2");
				PredictionService._Create_d__0.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>7__wrap2");
				PredictionService._Create_d__0.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, "<>u__3");
				PredictionService._Create_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, 100663373);
				PredictionService._Create_d__0.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr, 100663374);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x00002F9B File Offset: 0x0000119B
			public _Create_d__0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00008157 File Offset: 0x00006357
			public _Create_d__0()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService._Create_d__0>.NativeClassPtr))
			{
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x060001AF RID: 431 RVA: 0x0000816C File Offset: 0x0000636C
			// (set) Token: 0x060001B0 RID: 432 RVA: 0x00008194 File Offset: 0x00006394
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x000081B8 File Offset: 0x000063B8
			// (set) Token: 0x060001B2 RID: 434 RVA: 0x000081EC File Offset: 0x000063EC
			public unsafe AsyncTaskMethodBuilder<Prediction> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Prediction>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x060001B3 RID: 435 RVA: 0x00008214 File Offset: 0x00006414
			// (set) Token: 0x060001B4 RID: 436 RVA: 0x00008248 File Offset: 0x00006448
			public unsafe PredictionService field_Public_PredictionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_PredictionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_field_Public_PredictionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x060001B5 RID: 437 RVA: 0x00008270 File Offset: 0x00006470
			// (set) Token: 0x060001B6 RID: 438 RVA: 0x00008298 File Offset: 0x00006498
			public unsafe bool rawOutputs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_rawOutputs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_rawOutputs)) = value;
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060001B7 RID: 439 RVA: 0x000082BC File Offset: 0x000064BC
			// (set) Token: 0x060001B8 RID: 440 RVA: 0x000082F0 File Offset: 0x000064F0
			public unsafe Dictionary<string, Object> inputs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_inputs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_inputs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060001B9 RID: 441 RVA: 0x00008318 File Offset: 0x00006518
			// (set) Token: 0x060001BA RID: 442 RVA: 0x00008341 File Offset: 0x00006541
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x060001BB RID: 443 RVA: 0x00008368 File Offset: 0x00006568
			// (set) Token: 0x060001BC RID: 444 RVA: 0x0000839C File Offset: 0x0000659C
			public unsafe Nullable<int> dataUrlLimit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_dataUrlLimit);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr_dataUrlLimit), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x060001BD RID: 445 RVA: 0x000083C4 File Offset: 0x000065C4
			// (set) Token: 0x060001BE RID: 446 RVA: 0x000083F8 File Offset: 0x000065F8
			public unsafe PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService.ObjectCompilerGeneratedNPrivateSealedPrStkeBoraUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x060001BF RID: 447 RVA: 0x00008420 File Offset: 0x00006620
			// (set) Token: 0x060001C0 RID: 448 RVA: 0x00008454 File Offset: 0x00006654
			public unsafe Prediction _prediction_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr__prediction_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Prediction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr__prediction_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000847C File Offset: 0x0000667C
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x000084B0 File Offset: 0x000066B0
			public unsafe TaskAwaiter<Il2CppReferenceArray<PredictionService.ValueInput>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<PredictionService.ValueInput>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x000084D8 File Offset: 0x000066D8
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000850C File Offset: 0x0000670C
			public unsafe TaskAwaiter<Prediction> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Prediction>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x00008534 File Offset: 0x00006734
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x00008568 File Offset: 0x00006768
			public unsafe CloudPrediction __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CloudPrediction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x00008590 File Offset: 0x00006790
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x000085C4 File Offset: 0x000067C4
			public unsafe TaskAwaiter<Il2CppReferenceArray<Object>> __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<Object>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._Create_d__0.NativeFieldInfoPtr___u__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictionService_0;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeFieldInfoPtr_rawOutputs;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeFieldInfoPtr_inputs;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeFieldInfoPtr_dataUrlLimit;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr__prediction_5__2;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200002F RID: 47
		[ObfuscatedName("Function.Services.PredictionService/<ToObject>d__1")]
		public sealed class _ToObject_d__1 : ValueType
		{
			// Token: 0x060001C9 RID: 457 RVA: 0x000085EC File Offset: 0x000067EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1141063, XrefRangeEnd = 1141234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._ToObject_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00008634 File Offset: 0x00006834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1141234, XrefRangeEnd = 1141240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._ToObject_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001CB RID: 459 RVA: 0x00008694 File Offset: 0x00006894
			// Note: this type is marked as 'beforefieldinit'.
			static _ToObject_d__1()
			{
				Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "<ToObject>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr);
				PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, "<>1__state");
				PredictionService._ToObject_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, "<>t__builder");
				PredictionService._ToObject_d__1.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, "value");
				PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_PredictionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, "<>4__this");
				PredictionService._ToObject_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, "<>u__1");
				PredictionService._ToObject_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, 100663375);
				PredictionService._ToObject_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr, 100663376);
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToObject_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001CD RID: 461 RVA: 0x0000874B File Offset: 0x0000694B
			public _ToObject_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService._ToObject_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060001CE RID: 462 RVA: 0x00008760 File Offset: 0x00006960
			// (set) Token: 0x060001CF RID: 463 RVA: 0x00008788 File Offset: 0x00006988
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060001D0 RID: 464 RVA: 0x000087AC File Offset: 0x000069AC
			// (set) Token: 0x060001D1 RID: 465 RVA: 0x000087E0 File Offset: 0x000069E0
			public unsafe AsyncTaskMethodBuilder<Object> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x00008808 File Offset: 0x00006A08
			// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000883C File Offset: 0x00006A3C
			public unsafe Value value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060001D4 RID: 468 RVA: 0x00008864 File Offset: 0x00006A64
			// (set) Token: 0x060001D5 RID: 469 RVA: 0x00008898 File Offset: 0x00006A98
			public unsafe PredictionService field_Public_PredictionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_PredictionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr_field_Public_PredictionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x000088C0 File Offset: 0x00006AC0
			// (set) Token: 0x060001D7 RID: 471 RVA: 0x000088F4 File Offset: 0x00006AF4
			public unsafe TaskAwaiter<MemoryStream> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToObject_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictionService_0;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400010C RID: 268
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400010D RID: 269
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000030 RID: 48
		[ObfuscatedName("Function.Services.PredictionService/<ToValue>d__2")]
		public sealed class _ToValue_d__2 : ValueType
		{
			// Token: 0x060001D8 RID: 472 RVA: 0x0000891C File Offset: 0x00006B1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1141240, XrefRangeEnd = 1142057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x00008964 File Offset: 0x00006B64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142057, XrefRangeEnd = 1142063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictionService._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001DA RID: 474 RVA: 0x000089C4 File Offset: 0x00006BC4
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__2()
			{
				Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PredictionService>.NativeClassPtr, "<ToValue>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr);
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>1__state");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>t__builder");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "value");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_PredictionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>4__this");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "name");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "minUploadSize");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "key");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_shape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "shape");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "type");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__2");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__3");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__4");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__5");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__6");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__7");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__8");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__9");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__10");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__11");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<x>5__12");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>7__wrap12");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>7__wrap13");
				PredictionService._ToValue_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, "<>u__1");
				PredictionService._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, 100663377);
				PredictionService._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr, 100663378);
			}

			// Token: 0x060001DB RID: 475 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToValue_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001DC RID: 476 RVA: 0x00008BE3 File Offset: 0x00006DE3
			public _ToValue_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictionService._ToValue_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060001DD RID: 477 RVA: 0x00008BF8 File Offset: 0x00006DF8
			// (set) Token: 0x060001DE RID: 478 RVA: 0x00008C20 File Offset: 0x00006E20
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060001DF RID: 479 RVA: 0x00008C44 File Offset: 0x00006E44
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x00008C78 File Offset: 0x00006E78
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x00008CA0 File Offset: 0x00006EA0
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x00008CD4 File Offset: 0x00006ED4
			public unsafe Object value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x00008CFC File Offset: 0x00006EFC
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x00008D30 File Offset: 0x00006F30
			public unsafe PredictionService field_Public_PredictionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_PredictionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_field_Public_PredictionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x00008D58 File Offset: 0x00006F58
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x00008D81 File Offset: 0x00006F81
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x00008DA8 File Offset: 0x00006FA8
			// (set) Token: 0x060001E8 RID: 488 RVA: 0x00008DD0 File Offset: 0x00006FD0
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x00008DF4 File Offset: 0x00006FF4
			// (set) Token: 0x060001EA RID: 490 RVA: 0x00008E1D File Offset: 0x0000701D
			public unsafe string key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_key);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_key), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060001EB RID: 491 RVA: 0x00008E44 File Offset: 0x00007044
			// (set) Token: 0x060001EC RID: 492 RVA: 0x00008E78 File Offset: 0x00007078
			public unsafe Il2CppStructArray<int> shape
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_shape);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_shape), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060001ED RID: 493 RVA: 0x00008EA0 File Offset: 0x000070A0
			// (set) Token: 0x060001EE RID: 494 RVA: 0x00008ED4 File Offset: 0x000070D4
			public unsafe Nullable<Dtype> type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Dtype>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060001EF RID: 495 RVA: 0x00008EFC File Offset: 0x000070FC
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x00008F30 File Offset: 0x00007130
			public unsafe Il2CppStructArray<float> _x_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x00008F58 File Offset: 0x00007158
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x00008F8C File Offset: 0x0000718C
			public unsafe Il2CppStructArray<double> _x_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x00008FB4 File Offset: 0x000071B4
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x00008FE8 File Offset: 0x000071E8
			public unsafe Il2CppStructArray<sbyte> _x_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<sbyte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x00009010 File Offset: 0x00007210
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x00009044 File Offset: 0x00007244
			public unsafe Il2CppStructArray<short> _x_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000906C File Offset: 0x0000726C
			// (set) Token: 0x060001F8 RID: 504 RVA: 0x000090A0 File Offset: 0x000072A0
			public unsafe Il2CppStructArray<int> _x_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060001F9 RID: 505 RVA: 0x000090C8 File Offset: 0x000072C8
			// (set) Token: 0x060001FA RID: 506 RVA: 0x000090FC File Offset: 0x000072FC
			public unsafe Il2CppStructArray<long> _x_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__7);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__7), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060001FB RID: 507 RVA: 0x00009124 File Offset: 0x00007324
			// (set) Token: 0x060001FC RID: 508 RVA: 0x00009158 File Offset: 0x00007358
			public unsafe Il2CppStructArray<byte> _x_5__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__8);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__8), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060001FD RID: 509 RVA: 0x00009180 File Offset: 0x00007380
			// (set) Token: 0x060001FE RID: 510 RVA: 0x000091B4 File Offset: 0x000073B4
			public unsafe Il2CppStructArray<ushort> _x_5__9
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__9);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__9), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060001FF RID: 511 RVA: 0x000091DC File Offset: 0x000073DC
			// (set) Token: 0x06000200 RID: 512 RVA: 0x00009210 File Offset: 0x00007410
			public unsafe Il2CppStructArray<uint> _x_5__10
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__10);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__10), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06000201 RID: 513 RVA: 0x00009238 File Offset: 0x00007438
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000926C File Offset: 0x0000746C
			public unsafe Il2CppStructArray<ulong> _x_5__11
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__11);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__11), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000203 RID: 515 RVA: 0x00009294 File Offset: 0x00007494
			// (set) Token: 0x06000204 RID: 516 RVA: 0x000092C8 File Offset: 0x000074C8
			public unsafe Il2CppStructArray<bool> _x_5__12
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__12);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr__x_5__12), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06000205 RID: 517 RVA: 0x000092F0 File Offset: 0x000074F0
			// (set) Token: 0x06000206 RID: 518 RVA: 0x00009324 File Offset: 0x00007524
			public unsafe Value __7__wrap12
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap12);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap12), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000934C File Offset: 0x0000754C
			// (set) Token: 0x06000208 RID: 520 RVA: 0x00009380 File Offset: 0x00007580
			public unsafe Value __7__wrap13
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap13);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___7__wrap13), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000209 RID: 521 RVA: 0x000093A8 File Offset: 0x000075A8
			// (set) Token: 0x0600020A RID: 522 RVA: 0x000093DC File Offset: 0x000075DC
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictionService._ToValue_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400010E RID: 270
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400010F RID: 271
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000110 RID: 272
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000111 RID: 273
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_PredictionService_0;

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeFieldInfoPtr_key;

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeFieldInfoPtr_shape;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeFieldInfoPtr__x_5__2;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeFieldInfoPtr__x_5__3;

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeFieldInfoPtr__x_5__4;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeFieldInfoPtr__x_5__5;

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeFieldInfoPtr__x_5__6;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeFieldInfoPtr__x_5__7;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeFieldInfoPtr__x_5__8;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr__x_5__9;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr__x_5__10;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeFieldInfoPtr__x_5__11;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeFieldInfoPtr__x_5__12;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap12;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap13;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000031 RID: 49
		private sealed class MethodInfoStoreGeneric_ToStream_Private_Static_Stream_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000127 RID: 295
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PredictionService.NativeMethodInfoPtr_ToStream_Private_Static_Stream_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<PredictionService>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000032 RID: 50
		private sealed class MethodInfoStoreGeneric_ToArray_Private_Static_Il2CppArrayBase_1_T_MemoryStream_0<T>
		{
			// Token: 0x04000128 RID: 296
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PredictionService.NativeMethodInfoPtr_ToArray_Private_Static_Il2CppArrayBase_1_T_MemoryStream_0, Il2CppClassPointerStore<PredictionService>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000033 RID: 51
		private sealed class MethodInfoStoreGeneric_ToScalar_Private_Static_T_MemoryStream_0<T>
		{
			// Token: 0x04000129 RID: 297
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PredictionService.NativeMethodInfoPtr_ToScalar_Private_Static_T_MemoryStream_0, Il2CppClassPointerStore<PredictionService>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
