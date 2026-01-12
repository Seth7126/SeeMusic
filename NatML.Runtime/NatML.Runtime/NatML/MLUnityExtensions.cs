using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API;
using NatML.API.Types;
using UnityEngine;
using UnityEngine.Networking;

namespace NatML
{
	// Token: 0x0200001A RID: 26
	public static class MLUnityExtensions : global::Il2CppSystem.Object
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00006824 File Offset: 0x00004A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1120538, RefRangeEnd = 1120539, XrefRangeStart = 1120520, XrefRangeEnd = 1120538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NatMLClient CreateClient(string accessKey = null, string url = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions.NativeMethodInfoPtr_CreateClient_Public_Static_NatMLClient_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr3) : null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000689C File Offset: 0x00004A9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1120553, RefRangeEnd = 1120556, XrefRangeStart = 1120539, XrefRangeEnd = 1120553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> StreamingAssetsToAbsolutePath(string relativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions.NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000068FC File Offset: 0x00004AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120556, XrefRangeEnd = 1120562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Deconstruct(this Normalization norm, out Vector3 mean, out Vector3 std)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(norm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &std;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions.NativeMethodInfoPtr_Deconstruct_Public_Static_Void_Normalization_byref_Vector3_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006970 File Offset: 0x00004B70
		[CallerCount(0)]
		public unsafe static void Deconstruct(this AudioFormat format, out int sampleRate, out int channelCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions.NativeMethodInfoPtr_Deconstruct_Public_Static_Void_AudioFormat_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000069E4 File Offset: 0x00004BE4
		// Note: this type is marked as 'beforefieldinit'.
		static MLUnityExtensions()
		{
			Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML", "MLUnityExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr);
			MLUnityExtensions.NativeMethodInfoPtr_CreateClient_Public_Static_NatMLClient_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr, 100663380);
			MLUnityExtensions.NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr, 100663381);
			MLUnityExtensions.NativeMethodInfoPtr_Deconstruct_Public_Static_Void_Normalization_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr, 100663382);
			MLUnityExtensions.NativeMethodInfoPtr_Deconstruct_Public_Static_Void_AudioFormat_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr, 100663383);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002833 File Offset: 0x00000A33
		public MLUnityExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_CreateClient_Public_Static_NatMLClient_String_String_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_Deconstruct_Public_Static_Void_Normalization_byref_Vector3_byref_Vector3_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_Deconstruct_Public_Static_Void_AudioFormat_byref_Int32_byref_Int32_0;

		// Token: 0x0200001B RID: 27
		[ObfuscatedName("NatML.MLUnityExtensions/<StreamingAssetsToAbsolutePath>d__1")]
		public sealed class _StreamingAssetsToAbsolutePath_d__1 : ValueType
		{
			// Token: 0x0600011C RID: 284 RVA: 0x00006A64 File Offset: 0x00004C64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120450, XrefRangeEnd = 1120514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00006AAC File Offset: 0x00004CAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1120514, XrefRangeEnd = 1120520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00006B0C File Offset: 0x00004D0C
			// Note: this type is marked as 'beforefieldinit'.
			static _StreamingAssetsToAbsolutePath_d__1()
			{
				Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLUnityExtensions>.NativeClassPtr, "<StreamingAssetsToAbsolutePath>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr);
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "<>1__state");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "<>t__builder");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_relativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "relativePath");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__persistentPath_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "<persistentPath>5__2");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__request_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "<request>5__3");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, "<>u__1");
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, 100663384);
				MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr, 100663385);
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00004243 File Offset: 0x00002443
			public _StreamingAssetsToAbsolutePath_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00006BD7 File Offset: 0x00004DD7
			public _StreamingAssetsToAbsolutePath_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00006BEC File Offset: 0x00004DEC
			// (set) Token: 0x06000122 RID: 290 RVA: 0x00006C14 File Offset: 0x00004E14
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000123 RID: 291 RVA: 0x00006C38 File Offset: 0x00004E38
			// (set) Token: 0x06000124 RID: 292 RVA: 0x00006C6C File Offset: 0x00004E6C
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000125 RID: 293 RVA: 0x00006C94 File Offset: 0x00004E94
			// (set) Token: 0x06000126 RID: 294 RVA: 0x00006CBD File Offset: 0x00004EBD
			public unsafe string relativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_relativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr_relativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000127 RID: 295 RVA: 0x00006CE4 File Offset: 0x00004EE4
			// (set) Token: 0x06000128 RID: 296 RVA: 0x00006D0D File Offset: 0x00004F0D
			public unsafe string _persistentPath_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__persistentPath_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__persistentPath_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x06000129 RID: 297 RVA: 0x00006D34 File Offset: 0x00004F34
			// (set) Token: 0x0600012A RID: 298 RVA: 0x00006D68 File Offset: 0x00004F68
			public unsafe UnityWebRequest _request_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__request_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr__request_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x0600012B RID: 299 RVA: 0x00006D90 File Offset: 0x00004F90
			// (set) Token: 0x0600012C RID: 300 RVA: 0x00006DB8 File Offset: 0x00004FB8
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLUnityExtensions._StreamingAssetsToAbsolutePath_d__1.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeFieldInfoPtr_relativePath;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeFieldInfoPtr__persistentPath_5__2;

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeFieldInfoPtr__request_5__3;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
