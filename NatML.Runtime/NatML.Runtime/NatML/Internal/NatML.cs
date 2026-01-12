using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;
using NatML.API.Types;

namespace NatML.Internal
{
	// Token: 0x02000024 RID: 36
	public static class NatML : Object
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000887C File Offset: 0x00006A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120896, XrefRangeEnd = 1120898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateModelConfiguration(out IntPtr configuration)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &configuration;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateModelConfiguration_Public_Static_Void_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000088C4 File Offset: 0x00006AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120898, XrefRangeEnd = 1120900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseModelConfiguration(this IntPtr configuration)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configuration;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReleaseModelConfiguration_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000890C File Offset: 0x00006B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120900, XrefRangeEnd = 1120902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetComputeTarget(this IntPtr configuration, MLEdgeModel.ComputeTarget target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configuration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_SetComputeTarget_Public_Static_Void_IntPtr_ComputeTarget_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00008964 File Offset: 0x00006B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120902, XrefRangeEnd = 1120904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetComputeDevice(this IntPtr configuration, IntPtr device)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configuration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref device;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_SetComputeDevice_Public_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000089BC File Offset: 0x00006BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120904, XrefRangeEnd = 1120907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFingerprint(this IntPtr configuration, string fingerprint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configuration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fingerprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_SetFingerprint_Public_Static_Void_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00008A1C File Offset: 0x00006C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120907, XrefRangeEnd = 1120910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSecret(this IntPtr configuration, string secret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configuration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(secret);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_SetSecret_Public_Static_Void_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00008A7C File Offset: 0x00006C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120910, XrefRangeEnd = 1120912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateSecret(NatML.SecretCreationHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateSecret_Public_Static_Void_SecretCreationHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00008ADC File Offset: 0x00006CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120912, XrefRangeEnd = 1120914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateModel(Il2CppStructArray<byte> buffer, long bufferSize, IntPtr options, NatML.ModelCreationHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateModel_Public_Static_Void_Il2CppStructArray_1_Byte_Int64_IntPtr_ModelCreationHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00008B78 File Offset: 0x00006D78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120916, RefRangeEnd = 1120918, XrefRangeStart = 1120914, XrefRangeEnd = 1120916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseModel(this IntPtr model)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReleaseModel_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00008BC0 File Offset: 0x00006DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120918, XrefRangeEnd = 1120920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MetadataCount(this IntPtr model)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_MetadataCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00008C14 File Offset: 0x00006E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120920, XrefRangeEnd = 1120924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MetadataKey(this IntPtr model, int index, StringBuilder dest, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_MetadataKey_Public_Static_Void_IntPtr_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00008C98 File Offset: 0x00006E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120924, XrefRangeEnd = 1120930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MetadataValue(this IntPtr model, string key, StringBuilder dest, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_MetadataValue_Public_Static_Void_IntPtr_String_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00008D20 File Offset: 0x00006F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120930, XrefRangeEnd = 1120932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InputFeatureCount(this IntPtr model)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_InputFeatureCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00008D74 File Offset: 0x00006F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120932, XrefRangeEnd = 1120934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InputFeatureType(this IntPtr model, int index, out IntPtr type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_InputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00008DE0 File Offset: 0x00006FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120934, XrefRangeEnd = 1120936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OutputFeatureCount(this IntPtr model)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_OutputFeatureCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00008E34 File Offset: 0x00007034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120936, XrefRangeEnd = 1120938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OutputFeatureType(this IntPtr model, int index, out IntPtr type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_OutputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00008EA0 File Offset: 0x000070A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120938, XrefRangeEnd = 1120944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Predict(this IntPtr model, [In] Il2CppStructArray<IntPtr> inputs, [Out] Il2CppStructArray<IntPtr> outputs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inputs);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_Predict_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Il2CppStructArray_1_IntPtr_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*outputs = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00008F2C File Offset: 0x0000712C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1120946, RefRangeEnd = 1120957, XrefRangeStart = 1120944, XrefRangeEnd = 1120946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseFeature(this IntPtr feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReleaseFeature_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00008F74 File Offset: 0x00007174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120957, XrefRangeEnd = 1120959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FeatureType(this IntPtr feature, out IntPtr type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureType_Public_Static_Void_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00008FD0 File Offset: 0x000071D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120961, RefRangeEnd = 1120964, XrefRangeStart = 1120959, XrefRangeEnd = 1120961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr FeatureData(this IntPtr feature)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureData_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009024 File Offset: 0x00007224
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1120966, RefRangeEnd = 1120967, XrefRangeStart = 1120964, XrefRangeEnd = 1120966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateFeature(void* data, [In] Il2CppStructArray<int> shape, int dims, Dtype type, int flags, out IntPtr feature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dims;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feature;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Il2CppStructArray_1_Int32_Int32_Dtype_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000090D4 File Offset: 0x000072D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120967, XrefRangeEnd = 1120969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateFeature(void* pixelBuffer, int width, int height, [In] Il2CppStructArray<int> shape, Dtype type, float* mean, float* std, int flags, out IntPtr feature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shape);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mean);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(std);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feature;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Int32_Int32_Il2CppStructArray_1_Int32_Dtype_ptr_Single_ptr_Single_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000091C8 File Offset: 0x000073C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120969, XrefRangeEnd = 1120971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateFeature(float* sampleBuffer, int bufferSampleRate, [In] Il2CppStructArray<int> bufferShape, int sampleRate, int channelCount, Dtype type, [In] Il2CppStructArray<float> mean, [In] Il2CppStructArray<float> std, int flags, out IntPtr feature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufferShape);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mean);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(std);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feature;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Single_Int32_Il2CppStructArray_1_Int32_Int32_Int32_Dtype_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000092D0 File Offset: 0x000074D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120971, XrefRangeEnd = 1120973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTo(void* srcBuffer, int width, int height, int* rect, float rotation, byte* background, void* dstBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srcBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rect);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(background);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CopyTo_Public_Static_Void_ptr_Void_Int32_Int32_ptr_Int32_Single_ptr_Byte_ptr_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000939C File Offset: 0x0000759C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1120975, RefRangeEnd = 1120979, XrefRangeStart = 1120973, XrefRangeEnd = 1120975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseFeatureType(this IntPtr type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReleaseFeatureType_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000093E4 File Offset: 0x000075E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120979, XrefRangeEnd = 1120983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FeatureTypeName(this IntPtr type, StringBuilder dest, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureTypeName_Public_Static_Void_IntPtr_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00009454 File Offset: 0x00007654
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120985, RefRangeEnd = 1120987, XrefRangeStart = 1120983, XrefRangeEnd = 1120985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dtype FeatureTypeDataType(this IntPtr type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureTypeDataType_Public_Static_Dtype_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000094A8 File Offset: 0x000076A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120989, RefRangeEnd = 1120991, XrefRangeStart = 1120987, XrefRangeEnd = 1120989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FeatureTypeDimensions(this IntPtr type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureTypeDimensions_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000094FC File Offset: 0x000076FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1120997, RefRangeEnd = 1121001, XrefRangeStart = 1120991, XrefRangeEnd = 1120997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FeatureTypeShape(this IntPtr type, [Out] Il2CppStructArray<int> shape, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_FeatureTypeShape_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*shape = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00009584 File Offset: 0x00007784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121001, XrefRangeEnd = 1121004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVideoFormat(string path, out int width, out int height, out int frames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_GetVideoFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000960C File Offset: 0x0000780C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121004, XrefRangeEnd = 1121007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetAudioFormat(string path, out int sampleRate, out int channelCount, out int sampleCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &channelCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sampleCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_GetAudioFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00009694 File Offset: 0x00007894
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1121009, RefRangeEnd = 1121017, XrefRangeStart = 1121007, XrefRangeEnd = 1121009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseFeatureReader(this IntPtr reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reader;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReleaseFeatureReader_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000096DC File Offset: 0x000078DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121017, XrefRangeEnd = 1121019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReadNextFeature(this IntPtr reader, out long timestamp, out IntPtr feature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reader;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &timestamp;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feature;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_ReadNextFeature_Public_Static_Void_IntPtr_byref_Int64_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000974C File Offset: 0x0000794C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121019, XrefRangeEnd = 1121022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateImageFeatureReader(string path, out IntPtr reader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &reader;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateImageFeatureReader_Public_Static_Void_String_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000097AC File Offset: 0x000079AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121022, XrefRangeEnd = 1121025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateAudioFeatureReader(string path, out IntPtr reader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &reader;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.NativeMethodInfoPtr_CreateAudioFeatureReader_Public_Static_Void_String_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000980C File Offset: 0x00007A0C
		// Note: this type is marked as 'beforefieldinit'.
		static NatML()
		{
			Il2CppClassPointerStore<NatML>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Internal", "NatML");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NatML>.NativeClassPtr);
			NatML.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatML>.NativeClassPtr, "Version");
			NatML.NativeFieldInfoPtr_Assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatML>.NativeClassPtr, "Assembly");
			NatML.NativeMethodInfoPtr_CreateModelConfiguration_Public_Static_Void_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663427);
			NatML.NativeMethodInfoPtr_ReleaseModelConfiguration_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663428);
			NatML.NativeMethodInfoPtr_SetComputeTarget_Public_Static_Void_IntPtr_ComputeTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663429);
			NatML.NativeMethodInfoPtr_SetComputeDevice_Public_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663430);
			NatML.NativeMethodInfoPtr_SetFingerprint_Public_Static_Void_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663431);
			NatML.NativeMethodInfoPtr_SetSecret_Public_Static_Void_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663432);
			NatML.NativeMethodInfoPtr_CreateSecret_Public_Static_Void_SecretCreationHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663433);
			NatML.NativeMethodInfoPtr_CreateModel_Public_Static_Void_Il2CppStructArray_1_Byte_Int64_IntPtr_ModelCreationHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663434);
			NatML.NativeMethodInfoPtr_ReleaseModel_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663435);
			NatML.NativeMethodInfoPtr_MetadataCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663436);
			NatML.NativeMethodInfoPtr_MetadataKey_Public_Static_Void_IntPtr_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663437);
			NatML.NativeMethodInfoPtr_MetadataValue_Public_Static_Void_IntPtr_String_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663438);
			NatML.NativeMethodInfoPtr_InputFeatureCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663439);
			NatML.NativeMethodInfoPtr_InputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663440);
			NatML.NativeMethodInfoPtr_OutputFeatureCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663441);
			NatML.NativeMethodInfoPtr_OutputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663442);
			NatML.NativeMethodInfoPtr_Predict_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Il2CppStructArray_1_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663443);
			NatML.NativeMethodInfoPtr_ReleaseFeature_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663444);
			NatML.NativeMethodInfoPtr_FeatureType_Public_Static_Void_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663445);
			NatML.NativeMethodInfoPtr_FeatureData_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663446);
			NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Il2CppStructArray_1_Int32_Int32_Dtype_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663447);
			NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Int32_Int32_Il2CppStructArray_1_Int32_Dtype_ptr_Single_ptr_Single_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663448);
			NatML.NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Single_Int32_Il2CppStructArray_1_Int32_Int32_Int32_Dtype_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663449);
			NatML.NativeMethodInfoPtr_CopyTo_Public_Static_Void_ptr_Void_Int32_Int32_ptr_Int32_Single_ptr_Byte_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663450);
			NatML.NativeMethodInfoPtr_ReleaseFeatureType_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663451);
			NatML.NativeMethodInfoPtr_FeatureTypeName_Public_Static_Void_IntPtr_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663452);
			NatML.NativeMethodInfoPtr_FeatureTypeDataType_Public_Static_Dtype_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663453);
			NatML.NativeMethodInfoPtr_FeatureTypeDimensions_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663454);
			NatML.NativeMethodInfoPtr_FeatureTypeShape_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663455);
			NatML.NativeMethodInfoPtr_GetVideoFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663456);
			NatML.NativeMethodInfoPtr_GetAudioFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663457);
			NatML.NativeMethodInfoPtr_ReleaseFeatureReader_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663458);
			NatML.NativeMethodInfoPtr_ReadNextFeature_Public_Static_Void_IntPtr_byref_Int64_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663459);
			NatML.NativeMethodInfoPtr_CreateImageFeatureReader_Public_Static_Void_String_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663460);
			NatML.NativeMethodInfoPtr_CreateAudioFeatureReader_Public_Static_Void_String_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML>.NativeClassPtr, 100663461);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00002833 File Offset: 0x00000A33
		public NatML(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00009B20 File Offset: 0x00007D20
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00009B40 File Offset: 0x00007D40
		public unsafe static string Version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NatML.NativeFieldInfoPtr_Version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NatML.NativeFieldInfoPtr_Version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00009B58 File Offset: 0x00007D58
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00009B78 File Offset: 0x00007D78
		public unsafe static string Assembly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NatML.NativeFieldInfoPtr_Assembly, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NatML.NativeFieldInfoPtr_Assembly, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_Assembly;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_CreateModelConfiguration_Public_Static_Void_byref_IntPtr_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseModelConfiguration_Public_Static_Void_IntPtr_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeTarget_Public_Static_Void_IntPtr_ComputeTarget_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeDevice_Public_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_SetFingerprint_Public_Static_Void_IntPtr_String_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_SetSecret_Public_Static_Void_IntPtr_String_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_CreateSecret_Public_Static_Void_SecretCreationHandler_IntPtr_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_CreateModel_Public_Static_Void_Il2CppStructArray_1_Byte_Int64_IntPtr_ModelCreationHandler_IntPtr_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseModel_Public_Static_Void_IntPtr_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_MetadataCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_MetadataKey_Public_Static_Void_IntPtr_Int32_StringBuilder_Int32_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_MetadataValue_Public_Static_Void_IntPtr_String_StringBuilder_Int32_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_InputFeatureCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_InputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_OutputFeatureCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_OutputFeatureType_Public_Static_Void_IntPtr_Int32_byref_IntPtr_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_Predict_Public_Static_Void_IntPtr_Il2CppStructArray_1_IntPtr_Il2CppStructArray_1_IntPtr_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFeature_Public_Static_Void_IntPtr_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_FeatureType_Public_Static_Void_IntPtr_byref_IntPtr_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_FeatureData_Public_Static_IntPtr_IntPtr_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Il2CppStructArray_1_Int32_Int32_Dtype_Int32_byref_IntPtr_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Void_Int32_Int32_Il2CppStructArray_1_Int32_Dtype_ptr_Single_ptr_Single_Int32_byref_IntPtr_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_CreateFeature_Public_Static_Void_ptr_Single_Int32_Il2CppStructArray_1_Int32_Int32_Int32_Dtype_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_byref_IntPtr_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Static_Void_ptr_Void_Int32_Int32_ptr_Int32_Single_ptr_Byte_ptr_Void_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFeatureType_Public_Static_Void_IntPtr_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_FeatureTypeName_Public_Static_Void_IntPtr_StringBuilder_Int32_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_FeatureTypeDataType_Public_Static_Dtype_IntPtr_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_FeatureTypeDimensions_Public_Static_Int32_IntPtr_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_FeatureTypeShape_Public_Static_Void_IntPtr_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioFormat_Public_Static_Void_String_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFeatureReader_Public_Static_Void_IntPtr_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_ReadNextFeature_Public_Static_Void_IntPtr_byref_Int64_byref_IntPtr_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_CreateImageFeatureReader_Public_Static_Void_String_byref_IntPtr_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_CreateAudioFeatureReader_Public_Static_Void_String_byref_IntPtr_0;

		// Token: 0x02000025 RID: 37
		public sealed class ModelCreationHandler : MulticastDelegate
		{
			// Token: 0x060001AC RID: 428 RVA: 0x00009B90 File Offset: 0x00007D90
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110355, XrefRangeEnd = 1110361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModelCreationHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.ModelCreationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x00009C08 File Offset: 0x00007E08
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref model;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.ModelCreationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00009C70 File Offset: 0x00007E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120884, XrefRangeEnd = 1120890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr model, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref model;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.ModelCreationHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060001AF RID: 431 RVA: 0x00009D1C File Offset: 0x00007F1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.ModelCreationHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00009D78 File Offset: 0x00007F78
			// Note: this type is marked as 'beforefieldinit'.
			static ModelCreationHandler()
			{
				Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NatML>.NativeClassPtr, "ModelCreationHandler");
				NatML.ModelCreationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr, 100663462);
				NatML.ModelCreationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr, 100663463);
				NatML.ModelCreationHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr, 100663464);
				NatML.ModelCreationHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.ModelCreationHandler>.NativeClassPtr, 100663465);
			}

			// Token: 0x060001B1 RID: 433 RVA: 0x00009DE9 File Offset: 0x00007FE9
			public ModelCreationHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001B2 RID: 434 RVA: 0x00009DF2 File Offset: 0x00007FF2
			public static implicit operator NatML.ModelCreationHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<NatML.ModelCreationHandler>(A_0);
			}

			// Token: 0x060001B3 RID: 435 RVA: 0x00009DFA File Offset: 0x00007FFA
			public static NatML.ModelCreationHandler operator +(NatML.ModelCreationHandler A_0, NatML.ModelCreationHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NatML.ModelCreationHandler>();
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00009E08 File Offset: 0x00008008
			public static NatML.ModelCreationHandler operator -(NatML.ModelCreationHandler A_0, NatML.ModelCreationHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NatML.ModelCreationHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000026 RID: 38
		public sealed class SecretCreationHandler : MulticastDelegate
		{
			// Token: 0x060001B5 RID: 437 RVA: 0x00009E1C File Offset: 0x0000801C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110355, XrefRangeEnd = 1110361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SecretCreationHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.SecretCreationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B6 RID: 438 RVA: 0x00009E94 File Offset: 0x00008094
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr secret)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.SecretCreationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B7 RID: 439 RVA: 0x00009EFC File Offset: 0x000080FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120890, XrefRangeEnd = 1120896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr secret, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secret;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.SecretCreationHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x00009FA8 File Offset: 0x000081A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatML.SecretCreationHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x0000A004 File Offset: 0x00008204
			// Note: this type is marked as 'beforefieldinit'.
			static SecretCreationHandler()
			{
				Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NatML>.NativeClassPtr, "SecretCreationHandler");
				NatML.SecretCreationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr, 100663466);
				NatML.SecretCreationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr, 100663467);
				NatML.SecretCreationHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr, 100663468);
				NatML.SecretCreationHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatML.SecretCreationHandler>.NativeClassPtr, 100663469);
			}

			// Token: 0x060001BA RID: 442 RVA: 0x00009DE9 File Offset: 0x00007FE9
			public SecretCreationHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001BB RID: 443 RVA: 0x0000A075 File Offset: 0x00008275
			public static implicit operator NatML.SecretCreationHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<NatML.SecretCreationHandler>(A_0);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x0000A07D File Offset: 0x0000827D
			public static NatML.SecretCreationHandler operator +(NatML.SecretCreationHandler A_0, NatML.SecretCreationHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NatML.SecretCreationHandler>();
			}

			// Token: 0x060001BD RID: 445 RVA: 0x0000A08B File Offset: 0x0000828B
			public static NatML.SecretCreationHandler operator -(NatML.SecretCreationHandler A_0, NatML.SecretCreationHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NatML.SecretCreationHandler>();
				}
				return delegate2;
			}

			// Token: 0x0400010C RID: 268
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400010D RID: 269
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x0400010E RID: 270
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400010F RID: 271
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
