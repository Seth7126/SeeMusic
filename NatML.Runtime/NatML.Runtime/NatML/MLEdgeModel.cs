using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API;
using NatML.API.Types;
using NatML.Features;
using NatML.Internal;
using UnityEngine;

namespace NatML
{
	// Token: 0x02000009 RID: 9
	public sealed class MLEdgeModel : MLModel
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002C54 File Offset: 0x00000E54
		public unsafe Il2CppStringArray labels
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_get_labels_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002CAC File Offset: 0x00000EAC
		public unsafe Normalization normalization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_get_normalization_Public_get_Normalization_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Normalization>(intPtr3) : null;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002D04 File Offset: 0x00000F04
		public unsafe AspectMode aspectMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119904, XrefRangeEnd = 1119905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_get_aspectMode_Public_get_AspectMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002D54 File Offset: 0x00000F54
		public unsafe AudioFormat audioFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_get_audioFormat_Public_get_AudioFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioFormat>(intPtr3) : null;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002DAC File Offset: 0x00000FAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119920, RefRangeEnd = 1119921, XrefRangeStart = 1119905, XrefRangeEnd = 1119920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLFeatureCollection<MLEdgeFeature> Predict(Il2CppStructArray<MLEdgeFeature> inputs = null)
		{
			if (inputs == null)
			{
				inputs = new Il2CppStructArray<MLEdgeFeature>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Predict_Public_MLFeatureCollection_1_MLEdgeFeature_Il2CppStructArray_1_MLEdgeFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLFeatureCollection<MLEdgeFeature>(intPtr);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002E24 File Offset: 0x00001024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119921, XrefRangeEnd = 1119922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002E68 File Offset: 0x00001068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119922, XrefRangeEnd = 1119959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLEdgeModel> Create(string tagOrPath, MLEdgeModel.Configuration configuration = null, string accessKey = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tagOrPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLEdgeModel>>(intPtr3) : null;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002EF8 File Offset: 0x000010F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119975, RefRangeEnd = 1119976, XrefRangeStart = 1119959, XrefRangeEnd = 1119975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLEdgeModel> Create(string tagOrPath, MLEdgeModel.Configuration configuration, NatMLClient client)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tagOrPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(client);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_NatMLClient_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLEdgeModel>>(intPtr3) : null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002F88 File Offset: 0x00001188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119976, XrefRangeEnd = 1119981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLEdgeModel> Create(MLModelData modelData, MLEdgeModel.Configuration configuration = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(modelData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_MLModelData_Configuration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLEdgeModel>>(intPtr3) : null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003000 File Offset: 0x00001200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119981, XrefRangeEnd = 1120057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLEdgeModel(IntPtr model, PredictorSession session)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref model;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(session);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_PredictorSession_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003078 File Offset: 0x00001278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120057, XrefRangeEnd = 1120096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000030C4 File Offset: 0x000012C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120145, RefRangeEnd = 1120147, XrefRangeStart = 1120096, XrefRangeEnd = 1120145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MLEdgeModel> Create(PredictorSession session, Il2CppStructArray<byte> graph, MLEdgeModel.Configuration config)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(session);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(config);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_Create_Private_Static_Task_1_MLEdgeModel_PredictorSession_Il2CppStructArray_1_Byte_Configuration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MLEdgeModel>>(intPtr3) : null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003154 File Offset: 0x00001354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120147, XrefRangeEnd = 1120167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> CreateSecret()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_CreateSecret_Internal_Static_Task_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000319C File Offset: 0x0000139C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120167, XrefRangeEnd = 1120176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCache()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_ClearCache_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000031D0 File Offset: 0x000013D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120176, XrefRangeEnd = 1120187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnCreateModel(IntPtr context, IntPtr model)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref model;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_OnCreateModel_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003228 File Offset: 0x00001428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120187, XrefRangeEnd = 1120193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnCreateSecret(IntPtr context, IntPtr secret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_OnCreateSecret_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003280 File Offset: 0x00001480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120193, XrefRangeEnd = 1120216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnInitialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000032B4 File Offset: 0x000014B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1120232, RefRangeEnd = 1120233, XrefRangeStart = 1120216, XrefRangeEnd = 1120232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PredictorSession SessionFromCache(string tag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_SessionFromCache_Private_Static_PredictorSession_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr3) : null;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003314 File Offset: 0x00001514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120233, XrefRangeEnd = 1120248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<PredictorSession> SessionFromHub(string tag, NatMLClient client)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(client);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_SessionFromHub_Private_Static_Task_1_PredictorSession_String_NatMLClient_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<PredictorSession>>(intPtr3) : null;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000338C File Offset: 0x0000158C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120248, XrefRangeEnd = 1120263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppStructArray<byte>> LoadSessionGraph(PredictorSession session, NatMLClient client)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(session);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(client);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_LoadSessionGraph_Private_Static_Task_1_Il2CppStructArray_1_Byte_PredictorSession_NatMLClient_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppStructArray<byte>>>(intPtr3) : null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003404 File Offset: 0x00001604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120263, XrefRangeEnd = 1120274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task CacheSession(PredictorSession session, Il2CppStructArray<byte> graph)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(session);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(graph);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_CacheSession_Private_Static_Task_PredictorSession_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000347C File Offset: 0x0000167C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120287, RefRangeEnd = 1120289, XrefRangeStart = 1120274, XrefRangeEnd = 1120287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSessionCachePath(string tag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_GetSessionCachePath_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000034D0 File Offset: 0x000016D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120300, RefRangeEnd = 1120303, XrefRangeStart = 1120289, XrefRangeEnd = 1120300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGraphCachePath(string fingerprint)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fingerprint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_GetGraphCachePath_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003524 File Offset: 0x00001724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120303, XrefRangeEnd = 1120315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<GraphFormat> FormatForFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_FormatForFile_Private_Static_Nullable_1_GraphFormat_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<GraphFormat>(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003578 File Offset: 0x00001778
		[CallerCount(0)]
		public unsafe static GraphFormat FormatForPlatform(RuntimePlatform platform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_FormatForPlatform_Private_Static_GraphFormat_RuntimePlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000035CC File Offset: 0x000017CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1120339, RefRangeEnd = 1120341, XrefRangeStart = 1120315, XrefRangeEnd = 1120339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLFeatureType CreateFeatureType([In] ref IntPtr type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.NativeMethodInfoPtr_CreateFeatureType_Private_Static_MLFeatureType_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLFeatureType>(intPtr3) : null;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003626 File Offset: 0x00001826
		public MLFeatureCollection<MLEdgeFeature> Predict(params MLEdgeFeature[] inputs)
		{
			return this.Predict(new Il2CppStructArray<MLEdgeFeature>(inputs));
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003638 File Offset: 0x00001838
		// Note: this type is marked as 'beforefieldinit'.
		static MLEdgeModel()
		{
			Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLEdgeModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr);
			MLEdgeModel.NativeFieldInfoPtr_model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "model");
			MLEdgeModel.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "session");
			MLEdgeModel.NativeFieldInfoPtr_rawInputFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "rawInputFeatures");
			MLEdgeModel.NativeFieldInfoPtr_rawOutputFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "rawOutputFeatures");
			MLEdgeModel.NativeFieldInfoPtr_outputFeatures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "outputFeatures");
			MLEdgeModel.NativeFieldInfoPtr_CachePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "CachePath");
			MLEdgeModel.NativeFieldInfoPtr_Platform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "Platform");
			MLEdgeModel.NativeFieldInfoPtr_Device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "Device");
			MLEdgeModel.NativeFieldInfoPtr_Extension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "Extension");
			MLEdgeModel.NativeMethodInfoPtr_get_labels_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663310);
			MLEdgeModel.NativeMethodInfoPtr_get_normalization_Public_get_Normalization_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663311);
			MLEdgeModel.NativeMethodInfoPtr_get_aspectMode_Public_get_AspectMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663312);
			MLEdgeModel.NativeMethodInfoPtr_get_audioFormat_Public_get_AudioFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663313);
			MLEdgeModel.NativeMethodInfoPtr_Predict_Public_MLFeatureCollection_1_MLEdgeFeature_Il2CppStructArray_1_MLEdgeFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663314);
			MLEdgeModel.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663315);
			MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663316);
			MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_NatMLClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663317);
			MLEdgeModel.NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_MLModelData_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663318);
			MLEdgeModel.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_PredictorSession_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663319);
			MLEdgeModel.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663320);
			MLEdgeModel.NativeMethodInfoPtr_Create_Private_Static_Task_1_MLEdgeModel_PredictorSession_Il2CppStructArray_1_Byte_Configuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663321);
			MLEdgeModel.NativeMethodInfoPtr_CreateSecret_Internal_Static_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663322);
			MLEdgeModel.NativeMethodInfoPtr_ClearCache_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663323);
			MLEdgeModel.NativeMethodInfoPtr_OnCreateModel_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663324);
			MLEdgeModel.NativeMethodInfoPtr_OnCreateSecret_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663325);
			MLEdgeModel.NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663326);
			MLEdgeModel.NativeMethodInfoPtr_SessionFromCache_Private_Static_PredictorSession_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663327);
			MLEdgeModel.NativeMethodInfoPtr_SessionFromHub_Private_Static_Task_1_PredictorSession_String_NatMLClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663328);
			MLEdgeModel.NativeMethodInfoPtr_LoadSessionGraph_Private_Static_Task_1_Il2CppStructArray_1_Byte_PredictorSession_NatMLClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663329);
			MLEdgeModel.NativeMethodInfoPtr_CacheSession_Private_Static_Task_PredictorSession_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663330);
			MLEdgeModel.NativeMethodInfoPtr_GetSessionCachePath_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663331);
			MLEdgeModel.NativeMethodInfoPtr_GetGraphCachePath_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663332);
			MLEdgeModel.NativeMethodInfoPtr_FormatForFile_Private_Static_Nullable_1_GraphFormat_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663333);
			MLEdgeModel.NativeMethodInfoPtr_FormatForPlatform_Private_Static_GraphFormat_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663334);
			MLEdgeModel.NativeMethodInfoPtr_CreateFeatureType_Private_Static_MLFeatureType_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, 100663335);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003924 File Offset: 0x00001B24
		public MLEdgeModel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003958 File Offset: 0x00001B58
		public unsafe IntPtr model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_model);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_model)) = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000397C File Offset: 0x00001B7C
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000039B0 File Offset: 0x00001BB0
		public unsafe PredictorSession session
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_session);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003A0C File Offset: 0x00001C0C
		public unsafe Il2CppStructArray<IntPtr> rawInputFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_rawInputFeatures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_rawInputFeatures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003A34 File Offset: 0x00001C34
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003A68 File Offset: 0x00001C68
		public unsafe Il2CppStructArray<IntPtr> rawOutputFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_rawOutputFeatures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_rawOutputFeatures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003A90 File Offset: 0x00001C90
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003AC4 File Offset: 0x00001CC4
		public unsafe Il2CppStructArray<MLEdgeFeature> outputFeatures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_outputFeatures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<MLEdgeFeature>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.NativeFieldInfoPtr_outputFeatures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003AEC File Offset: 0x00001CEC
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003B0C File Offset: 0x00001D0C
		public unsafe static string CachePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MLEdgeModel.NativeFieldInfoPtr_CachePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLEdgeModel.NativeFieldInfoPtr_CachePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003B24 File Offset: 0x00001D24
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003B42 File Offset: 0x00001D42
		public unsafe static RuntimePlatform Platform
		{
			get
			{
				RuntimePlatform runtimePlatform;
				IL2CPP.il2cpp_field_static_get_value(MLEdgeModel.NativeFieldInfoPtr_Platform, (void*)(&runtimePlatform));
				return runtimePlatform;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLEdgeModel.NativeFieldInfoPtr_Platform, (void*)(&value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003B54 File Offset: 0x00001D54
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003B74 File Offset: 0x00001D74
		public unsafe static string Device
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MLEdgeModel.NativeFieldInfoPtr_Device, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLEdgeModel.NativeFieldInfoPtr_Device, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003B8C File Offset: 0x00001D8C
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003BAC File Offset: 0x00001DAC
		public unsafe static string Extension
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MLEdgeModel.NativeFieldInfoPtr_Extension, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MLEdgeModel.NativeFieldInfoPtr_Extension, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_model;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_session;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_rawInputFeatures;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_rawOutputFeatures;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_outputFeatures;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_CachePath;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeFieldInfoPtr_Platform;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_Device;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeFieldInfoPtr_Extension;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_labels_Public_get_Il2CppStringArray_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_get_normalization_Public_get_Normalization_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_get_aspectMode_Public_get_AspectMode_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_get_audioFormat_Public_get_AudioFormat_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Predict_Public_MLFeatureCollection_1_MLEdgeFeature_Il2CppStructArray_1_MLEdgeFeature_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_String_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_String_Configuration_NatMLClient_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Task_1_MLEdgeModel_MLModelData_Configuration_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IntPtr_PredictorSession_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_Task_1_MLEdgeModel_PredictorSession_Il2CppStructArray_1_Byte_Configuration_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_CreateSecret_Internal_Static_Task_1_String_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_ClearCache_Internal_Static_Void_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_OnCreateModel_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_OnCreateSecret_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_SessionFromCache_Private_Static_PredictorSession_String_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_SessionFromHub_Private_Static_Task_1_PredictorSession_String_NatMLClient_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_LoadSessionGraph_Private_Static_Task_1_Il2CppStructArray_1_Byte_PredictorSession_NatMLClient_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_CacheSession_Private_Static_Task_PredictorSession_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_GetSessionCachePath_Private_Static_String_String_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphCachePath_Private_Static_String_String_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_FormatForFile_Private_Static_Nullable_1_GraphFormat_String_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_FormatForPlatform_Private_Static_GraphFormat_RuntimePlatform_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_CreateFeatureType_Private_Static_MLFeatureType_byref_IntPtr_0;

		// Token: 0x0200000A RID: 10
		[Flags]
		public enum ComputeTarget
		{
			// Token: 0x0400003C RID: 60
			Default = 0,
			// Token: 0x0400003D RID: 61
			EnumValue1 = 1,
			// Token: 0x0400003E RID: 62
			EnumValue2 = 2,
			// Token: 0x0400003F RID: 63
			EnumValue4 = 4,
			// Token: 0x04000040 RID: 64
			All = 7
		}

		// Token: 0x0200000B RID: 11
		public sealed class Configuration : global::Il2CppSystem.Object
		{
			// Token: 0x06000061 RID: 97 RVA: 0x00003BC4 File Offset: 0x00001DC4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1119473, RefRangeEnd = 1119474, XrefRangeStart = 1119470, XrefRangeEnd = 1119473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Configuration()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.Configuration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x00003C10 File Offset: 0x00001E10
			// Note: this type is marked as 'beforefieldinit'.
			static Configuration()
			{
				Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "Configuration");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr);
				MLEdgeModel.Configuration.NativeFieldInfoPtr_computeTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr, "computeTarget");
				MLEdgeModel.Configuration.NativeFieldInfoPtr_computeDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr, "computeDevice");
				MLEdgeModel.Configuration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel.Configuration>.NativeClassPtr, 100663337);
			}

			// Token: 0x06000063 RID: 99 RVA: 0x00002833 File Offset: 0x00000A33
			public Configuration(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000064 RID: 100 RVA: 0x00003C78 File Offset: 0x00001E78
			// (set) Token: 0x06000065 RID: 101 RVA: 0x00003CA0 File Offset: 0x00001EA0
			public unsafe MLEdgeModel.ComputeTarget computeTarget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.Configuration.NativeFieldInfoPtr_computeTarget);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.Configuration.NativeFieldInfoPtr_computeTarget)) = value;
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000066 RID: 102 RVA: 0x00003CC4 File Offset: 0x00001EC4
			// (set) Token: 0x06000067 RID: 103 RVA: 0x00003CEC File Offset: 0x00001EEC
			public unsafe IntPtr computeDevice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.Configuration.NativeFieldInfoPtr_computeDevice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.Configuration.NativeFieldInfoPtr_computeDevice)) = value;
				}
			}

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeFieldInfoPtr_computeTarget;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr_computeDevice;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000C RID: 12
		public sealed class EmbedAttribute : Attribute
		{
			// Token: 0x06000068 RID: 104 RVA: 0x00003D10 File Offset: 0x00001F10
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EmbedAttribute(string tag, string accessKey = null)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(tag);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(accessKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.EmbedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x00003D8C File Offset: 0x00001F8C
			// Note: this type is marked as 'beforefieldinit'.
			static EmbedAttribute()
			{
				Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "EmbedAttribute");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr);
				MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr, "tag");
				MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr, "accessKey");
				MLEdgeModel.EmbedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel.EmbedAttribute>.NativeClassPtr, 100663338);
			}

			// Token: 0x0600006A RID: 106 RVA: 0x000020D4 File Offset: 0x000002D4
			public EmbedAttribute(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003DF4 File Offset: 0x00001FF4
			// (set) Token: 0x0600006C RID: 108 RVA: 0x00003E1D File Offset: 0x0000201D
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600006D RID: 109 RVA: 0x00003E44 File Offset: 0x00002044
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00003E6D File Offset: 0x0000206D
			public unsafe string accessKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_accessKey);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.EmbedAttribute.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_accessKey;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
		}

		// Token: 0x0200000D RID: 13
		public sealed class ModelCreationRequest : global::Il2CppSystem.Object
		{
			// Token: 0x0600006F RID: 111 RVA: 0x00003E94 File Offset: 0x00002094
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModelCreationRequest(PredictorSession session, TaskCompletionSource<MLEdgeModel> tcs)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(session);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tcs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.ModelCreationRequest.NativeMethodInfoPtr__ctor_Public_Void_PredictorSession_TaskCompletionSource_1_MLEdgeModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00003F10 File Offset: 0x00002110
			// Note: this type is marked as 'beforefieldinit'.
			static ModelCreationRequest()
			{
				Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "ModelCreationRequest");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr);
				MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr, "session");
				MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_tcs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr, "tcs");
				MLEdgeModel.ModelCreationRequest.NativeMethodInfoPtr__ctor_Public_Void_PredictorSession_TaskCompletionSource_1_MLEdgeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel.ModelCreationRequest>.NativeClassPtr, 100663339);
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00002833 File Offset: 0x00000A33
			public ModelCreationRequest(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000072 RID: 114 RVA: 0x00003F78 File Offset: 0x00002178
			// (set) Token: 0x06000073 RID: 115 RVA: 0x00003FAC File Offset: 0x000021AC
			public unsafe PredictorSession session
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_session);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00003FD4 File Offset: 0x000021D4
			// (set) Token: 0x06000075 RID: 117 RVA: 0x00004008 File Offset: 0x00002208
			public unsafe TaskCompletionSource<MLEdgeModel> tcs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_tcs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<MLEdgeModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ModelCreationRequest.NativeFieldInfoPtr_tcs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr_session;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeFieldInfoPtr_tcs;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PredictorSession_TaskCompletionSource_1_MLEdgeModel_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("NatML.MLEdgeModel/<Create>d__14")]
		public sealed class _Create_d__14 : ValueType
		{
			// Token: 0x06000076 RID: 118 RVA: 0x00004030 File Offset: 0x00002230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119474, XrefRangeEnd = 1119654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._Create_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00004078 File Offset: 0x00002278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119654, XrefRangeEnd = 1119660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._Create_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000078 RID: 120 RVA: 0x000040D8 File Offset: 0x000022D8
			// Note: this type is marked as 'beforefieldinit'.
			static _Create_d__14()
			{
				Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "<Create>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr);
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>1__state");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>t__builder");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr_tagOrPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "tagOrPath");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "client");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr_configuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "configuration");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr__session_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<session>5__2");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr__graph_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<graph>5__3");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>u__1");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>u__2");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>u__3");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr__format_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<format>5__4");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr__stream_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<stream>5__5");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>u__4");
				MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, "<>u__5");
				MLEdgeModel._Create_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, 100663340);
				MLEdgeModel._Create_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr, 100663341);
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00004243 File Offset: 0x00002443
			public _Create_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600007A RID: 122 RVA: 0x0000424C File Offset: 0x0000244C
			public _Create_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel._Create_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x0600007B RID: 123 RVA: 0x00004260 File Offset: 0x00002460
			// (set) Token: 0x0600007C RID: 124 RVA: 0x00004288 File Offset: 0x00002488
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x0600007D RID: 125 RVA: 0x000042AC File Offset: 0x000024AC
			// (set) Token: 0x0600007E RID: 126 RVA: 0x000042E0 File Offset: 0x000024E0
			public unsafe AsyncTaskMethodBuilder<MLEdgeModel> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MLEdgeModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00004308 File Offset: 0x00002508
			// (set) Token: 0x06000080 RID: 128 RVA: 0x00004331 File Offset: 0x00002531
			public unsafe string tagOrPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_tagOrPath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_tagOrPath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00004358 File Offset: 0x00002558
			// (set) Token: 0x06000082 RID: 130 RVA: 0x0000438C File Offset: 0x0000258C
			public unsafe NatMLClient client
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_client);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000083 RID: 131 RVA: 0x000043B4 File Offset: 0x000025B4
			// (set) Token: 0x06000084 RID: 132 RVA: 0x000043E8 File Offset: 0x000025E8
			public unsafe MLEdgeModel.Configuration configuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_configuration);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLEdgeModel.Configuration>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr_configuration), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000085 RID: 133 RVA: 0x00004410 File Offset: 0x00002610
			// (set) Token: 0x06000086 RID: 134 RVA: 0x00004444 File Offset: 0x00002644
			public unsafe PredictorSession _session_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__session_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__session_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000087 RID: 135 RVA: 0x0000446C File Offset: 0x0000266C
			// (set) Token: 0x06000088 RID: 136 RVA: 0x000044A0 File Offset: 0x000026A0
			public unsafe Il2CppStructArray<byte> _graph_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__graph_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__graph_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000089 RID: 137 RVA: 0x000044C8 File Offset: 0x000026C8
			// (set) Token: 0x0600008A RID: 138 RVA: 0x000044FC File Offset: 0x000026FC
			public unsafe TaskAwaiter<PredictorSession> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<PredictorSession>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600008B RID: 139 RVA: 0x00004524 File Offset: 0x00002724
			// (set) Token: 0x0600008C RID: 140 RVA: 0x00004558 File Offset: 0x00002758
			public unsafe TaskAwaiter<Il2CppStructArray<byte>> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppStructArray<byte>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600008D RID: 141 RVA: 0x00004580 File Offset: 0x00002780
			// (set) Token: 0x0600008E RID: 142 RVA: 0x000045B2 File Offset: 0x000027B2
			public TaskAwaiter __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__3);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600008F RID: 143 RVA: 0x000045E8 File Offset: 0x000027E8
			// (set) Token: 0x06000090 RID: 144 RVA: 0x0000461C File Offset: 0x0000281C
			public unsafe Nullable<GraphFormat> _format_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__format_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<GraphFormat>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__format_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x06000091 RID: 145 RVA: 0x00004644 File Offset: 0x00002844
			// (set) Token: 0x06000092 RID: 146 RVA: 0x00004678 File Offset: 0x00002878
			public unsafe FileStream _stream_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__stream_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr__stream_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000093 RID: 147 RVA: 0x000046A0 File Offset: 0x000028A0
			// (set) Token: 0x06000094 RID: 148 RVA: 0x000046D4 File Offset: 0x000028D4
			public unsafe TaskAwaiter<int> __u__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000095 RID: 149 RVA: 0x000046FC File Offset: 0x000028FC
			// (set) Token: 0x06000096 RID: 150 RVA: 0x00004730 File Offset: 0x00002930
			public unsafe TaskAwaiter<MLEdgeModel> __u__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MLEdgeModel>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._Create_d__14.NativeFieldInfoPtr___u__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr_tagOrPath;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr_client;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr_configuration;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr__session_5__2;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr__graph_5__3;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr__format_5__4;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__5;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr___u__4;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr___u__5;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000F RID: 15
		[ObfuscatedName("NatML.MLEdgeModel/<SessionFromHub>d__34")]
		public sealed class _SessionFromHub_d__34 : ValueType
		{
			// Token: 0x06000097 RID: 151 RVA: 0x00004758 File Offset: 0x00002958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119660, XrefRangeEnd = 1119716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._SessionFromHub_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000098 RID: 152 RVA: 0x000047A0 File Offset: 0x000029A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119716, XrefRangeEnd = 1119722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._SessionFromHub_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000099 RID: 153 RVA: 0x00004800 File Offset: 0x00002A00
			// Note: this type is marked as 'beforefieldinit'.
			static _SessionFromHub_d__34()
			{
				Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "<SessionFromHub>d__34");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr);
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "<>1__state");
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "<>t__builder");
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "client");
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "tag");
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "<>u__1");
				MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, "<>u__2");
				MLEdgeModel._SessionFromHub_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, 100663342);
				MLEdgeModel._SessionFromHub_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr, 100663343);
			}

			// Token: 0x0600009A RID: 154 RVA: 0x00004243 File Offset: 0x00002443
			public _SessionFromHub_d__34(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600009B RID: 155 RVA: 0x000048CB File Offset: 0x00002ACB
			public _SessionFromHub_d__34()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel._SessionFromHub_d__34>.NativeClassPtr))
			{
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600009C RID: 156 RVA: 0x000048E0 File Offset: 0x00002AE0
			// (set) Token: 0x0600009D RID: 157 RVA: 0x00004908 File Offset: 0x00002B08
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x0600009E RID: 158 RVA: 0x0000492C File Offset: 0x00002B2C
			// (set) Token: 0x0600009F RID: 159 RVA: 0x00004960 File Offset: 0x00002B60
			public unsafe AsyncTaskMethodBuilder<PredictorSession> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<PredictorSession>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004988 File Offset: 0x00002B88
			// (set) Token: 0x060000A1 RID: 161 RVA: 0x000049BC File Offset: 0x00002BBC
			public unsafe NatMLClient client
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_client);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000A2 RID: 162 RVA: 0x000049E4 File Offset: 0x00002BE4
			// (set) Token: 0x060000A3 RID: 163 RVA: 0x00004A0D File Offset: 0x00002C0D
			public unsafe string tag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_tag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004A34 File Offset: 0x00002C34
			// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004A68 File Offset: 0x00002C68
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004A90 File Offset: 0x00002C90
			// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004AC4 File Offset: 0x00002CC4
			public unsafe TaskAwaiter<PredictorSession> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<PredictorSession>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._SessionFromHub_d__34.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeFieldInfoPtr_client;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeFieldInfoPtr_tag;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000010 RID: 16
		[ObfuscatedName("NatML.MLEdgeModel/<>c__DisplayClass35_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrseUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060000A8 RID: 168 RVA: 0x00004AEC File Offset: 0x00002CEC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A9 RID: 169 RVA: 0x00004B38 File Offset: 0x00002D38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119722, XrefRangeEnd = 1119740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadSessionGraph_b__0(NatMLSettings.Embed embed)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(embed);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeMethodInfoPtr__LoadSessionGraph_b__0_Internal_Boolean_Embed_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00004BA0 File Offset: 0x00002DA0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrseUnique()
			{
				Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "<>c__DisplayClass35_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr);
				MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr, "session");
				MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr, 100663344);
				MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeMethodInfoPtr__LoadSessionGraph_b__0_Internal_Boolean_Embed_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique>.NativeClassPtr, 100663345);
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedPrseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000AC RID: 172 RVA: 0x00004C08 File Offset: 0x00002E08
			// (set) Token: 0x060000AD RID: 173 RVA: 0x00004C3C File Offset: 0x00002E3C
			public unsafe PredictorSession session
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeFieldInfoPtr_session);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel.ObjectCompilerGeneratedNPrivateSealedPrseUnique.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeFieldInfoPtr_session;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr__LoadSessionGraph_b__0_Internal_Boolean_Embed_0;
		}

		// Token: 0x02000011 RID: 17
		[ObfuscatedName("NatML.MLEdgeModel/<LoadSessionGraph>d__35")]
		public sealed class _LoadSessionGraph_d__35 : ValueType
		{
			// Token: 0x060000AE RID: 174 RVA: 0x00004C64 File Offset: 0x00002E64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119740, XrefRangeEnd = 1119832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._LoadSessionGraph_d__35.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00004CAC File Offset: 0x00002EAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119832, XrefRangeEnd = 1119838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._LoadSessionGraph_d__35.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00004D0C File Offset: 0x00002F0C
			// Note: this type is marked as 'beforefieldinit'.
			static _LoadSessionGraph_d__35()
			{
				Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "<LoadSessionGraph>d__35");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr);
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<>1__state");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<>t__builder");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "session");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "client");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__fileStream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<fileStream>5__2");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__graph_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<graph>5__3");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<>u__1");
				MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, "<>u__2");
				MLEdgeModel._LoadSessionGraph_d__35.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, 100663346);
				MLEdgeModel._LoadSessionGraph_d__35.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr, 100663347);
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x00004243 File Offset: 0x00002443
			public _LoadSessionGraph_d__35(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00004DFF File Offset: 0x00002FFF
			public _LoadSessionGraph_d__35()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel._LoadSessionGraph_d__35>.NativeClassPtr))
			{
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004E14 File Offset: 0x00003014
			// (set) Token: 0x060000B4 RID: 180 RVA: 0x00004E3C File Offset: 0x0000303C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004E60 File Offset: 0x00003060
			// (set) Token: 0x060000B6 RID: 182 RVA: 0x00004E94 File Offset: 0x00003094
			public unsafe AsyncTaskMethodBuilder<Il2CppStructArray<byte>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppStructArray<byte>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004EBC File Offset: 0x000030BC
			// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004EF0 File Offset: 0x000030F0
			public unsafe PredictorSession session
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_session);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004F18 File Offset: 0x00003118
			// (set) Token: 0x060000BA RID: 186 RVA: 0x00004F4C File Offset: 0x0000314C
			public unsafe NatMLClient client
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_client);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060000BB RID: 187 RVA: 0x00004F74 File Offset: 0x00003174
			// (set) Token: 0x060000BC RID: 188 RVA: 0x00004FA8 File Offset: 0x000031A8
			public unsafe FileStream _fileStream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__fileStream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__fileStream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060000BD RID: 189 RVA: 0x00004FD0 File Offset: 0x000031D0
			// (set) Token: 0x060000BE RID: 190 RVA: 0x00005004 File Offset: 0x00003204
			public unsafe Il2CppStructArray<byte> _graph_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__graph_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr__graph_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060000BF RID: 191 RVA: 0x0000502C File Offset: 0x0000322C
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005060 File Offset: 0x00003260
			public unsafe TaskAwaiter<int> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005088 File Offset: 0x00003288
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x000050BC File Offset: 0x000032BC
			public unsafe TaskAwaiter<MemoryStream> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._LoadSessionGraph_d__35.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeFieldInfoPtr_session;

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeFieldInfoPtr_client;

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeFieldInfoPtr__fileStream_5__2;

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr__graph_5__3;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000012 RID: 18
		[ObfuscatedName("NatML.MLEdgeModel/<CacheSession>d__36")]
		public sealed class _CacheSession_d__36 : ValueType
		{
			// Token: 0x060000C3 RID: 195 RVA: 0x000050E4 File Offset: 0x000032E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119838, XrefRangeEnd = 1119900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._CacheSession_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C4 RID: 196 RVA: 0x0000512C File Offset: 0x0000332C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119900, XrefRangeEnd = 1119904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLEdgeModel._CacheSession_d__36.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x0000518C File Offset: 0x0000338C
			// Note: this type is marked as 'beforefieldinit'.
			static _CacheSession_d__36()
			{
				Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLEdgeModel>.NativeClassPtr, "<CacheSession>d__36");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr);
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<>1__state");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<>t__builder");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_session = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "session");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "graph");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionPath_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<sessionPath>5__2");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__graphStream_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<graphStream>5__3");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionStream_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<sessionStream>5__4");
				MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, "<>u__1");
				MLEdgeModel._CacheSession_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, 100663348);
				MLEdgeModel._CacheSession_d__36.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr, 100663349);
			}

			// Token: 0x060000C6 RID: 198 RVA: 0x00004243 File Offset: 0x00002443
			public _CacheSession_d__36(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C7 RID: 199 RVA: 0x0000527F File Offset: 0x0000347F
			public _CacheSession_d__36()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLEdgeModel._CacheSession_d__36>.NativeClassPtr))
			{
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005294 File Offset: 0x00003494
			// (set) Token: 0x060000C9 RID: 201 RVA: 0x000052BC File Offset: 0x000034BC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000CA RID: 202 RVA: 0x000052E0 File Offset: 0x000034E0
			// (set) Token: 0x060000CB RID: 203 RVA: 0x00005312 File Offset: 0x00003512
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000CC RID: 204 RVA: 0x00005348 File Offset: 0x00003548
			// (set) Token: 0x060000CD RID: 205 RVA: 0x0000537C File Offset: 0x0000357C
			public unsafe PredictorSession session
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_session);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PredictorSession>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_session), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000CE RID: 206 RVA: 0x000053A4 File Offset: 0x000035A4
			// (set) Token: 0x060000CF RID: 207 RVA: 0x000053D8 File Offset: 0x000035D8
			public unsafe Il2CppStructArray<byte> graph
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_graph);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr_graph), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005400 File Offset: 0x00003600
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x00005429 File Offset: 0x00003629
			public unsafe string _sessionPath_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionPath_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionPath_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005450 File Offset: 0x00003650
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00005484 File Offset: 0x00003684
			public unsafe FileStream _graphStream_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__graphStream_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__graphStream_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000D4 RID: 212 RVA: 0x000054AC File Offset: 0x000036AC
			// (set) Token: 0x060000D5 RID: 213 RVA: 0x000054E0 File Offset: 0x000036E0
			public unsafe StreamWriter _sessionStream_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionStream_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr__sessionStream_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005508 File Offset: 0x00003708
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000553A File Offset: 0x0000373A
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLEdgeModel._CacheSession_d__36.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeFieldInfoPtr_session;

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeFieldInfoPtr_graph;

			// Token: 0x04000073 RID: 115
			private static readonly IntPtr NativeFieldInfoPtr__sessionPath_5__2;

			// Token: 0x04000074 RID: 116
			private static readonly IntPtr NativeFieldInfoPtr__graphStream_5__3;

			// Token: 0x04000075 RID: 117
			private static readonly IntPtr NativeFieldInfoPtr__sessionStream_5__4;

			// Token: 0x04000076 RID: 118
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000077 RID: 119
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
