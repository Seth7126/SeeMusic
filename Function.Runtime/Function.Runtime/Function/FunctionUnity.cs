using System;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Function
{
	// Token: 0x02000007 RID: 7
	public static class FunctionUnity : global::Il2CppSystem.Object
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00002824 File Offset: 0x00000A24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1140475, RefRangeEnd = 1140480, XrefRangeStart = 1140453, XrefRangeEnd = 1140475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Function Create(string accessKey = null, string url = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(accessKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_Create_Public_Static_Function_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Function>(intPtr3) : null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000289C File Offset: 0x00000A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140480, XrefRangeEnd = 1140494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Value> ToValue(this Texture2D texture, int minUploadSize = 4096)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minUploadSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_Texture2D_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002910 File Offset: 0x00000B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140494, XrefRangeEnd = 1140508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Value> ToValue(this AudioClip clip, int minUploadSize = 4096)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minUploadSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_AudioClip_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Value>>(intPtr3) : null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002984 File Offset: 0x00000B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140508, XrefRangeEnd = 1140523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Texture2D> ToTexture(this Value value, Texture2D texture = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_ToTexture_Public_Static_Task_1_Texture2D_Value_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000029FC File Offset: 0x00000BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140523, XrefRangeEnd = 1140537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<AudioClip> ToAudioClip(this Value value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_ToAudioClip_Public_Static_Task_1_AudioClip_Value_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<AudioClip>>(intPtr3) : null;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002A5C File Offset: 0x00000C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140537, XrefRangeEnd = 1140551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> StreamingAssetsToAbsolutePath(string relativePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relativePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002ABC File Offset: 0x00000CBC
		public unsafe static string ClientId
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1140558, RefRangeEnd = 1140560, XrefRangeStart = 1140551, XrefRangeEnd = 1140558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.NativeMethodInfoPtr_get_ClientId_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002AF8 File Offset: 0x00000CF8
		// Note: this type is marked as 'beforefieldinit'.
		static FunctionUnity()
		{
			Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function", "FunctionUnity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr);
			FunctionUnity.NativeMethodInfoPtr_Create_Public_Static_Function_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663304);
			FunctionUnity.NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_Texture2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663305);
			FunctionUnity.NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_AudioClip_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663306);
			FunctionUnity.NativeMethodInfoPtr_ToTexture_Public_Static_Task_1_Texture2D_Value_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663307);
			FunctionUnity.NativeMethodInfoPtr_ToAudioClip_Public_Static_Task_1_AudioClip_Value_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663308);
			FunctionUnity.NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663309);
			FunctionUnity.NativeMethodInfoPtr_get_ClientId_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, 100663310);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000025B8 File Offset: 0x000007B8
		public FunctionUnity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Function_String_String_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_Texture2D_Int32_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_ToValue_Public_Static_Task_1_Value_AudioClip_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_ToTexture_Public_Static_Task_1_Texture2D_Value_Texture2D_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_ToAudioClip_Public_Static_Task_1_AudioClip_Value_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_StreamingAssetsToAbsolutePath_Public_Static_Task_1_String_String_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientId_Internal_Static_get_String_0;

		// Token: 0x02000008 RID: 8
		public sealed class DownloadUrlCreator : global::Il2CppSystem.Object
		{
			// Token: 0x0600002D RID: 45 RVA: 0x00002BB4 File Offset: 0x00000DB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140071, XrefRangeEnd = 1140081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DownloadUrlCreator(string url)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600002E RID: 46 RVA: 0x00002C18 File Offset: 0x00000E18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140081, XrefRangeEnd = 1140095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<string> Method_Public_Task_1_String_PDM_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_Method_Public_Task_1_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}

			// Token: 0x0600002F RID: 47 RVA: 0x00002C70 File Offset: 0x00000E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140095, XrefRangeEnd = 1140096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000030 RID: 48 RVA: 0x00002CB4 File Offset: 0x00000EB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140096, XrefRangeEnd = 1140110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<string> CreateFileURL()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_CreateFileURL_Private_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}

			// Token: 0x06000031 RID: 49 RVA: 0x00002D0C File Offset: 0x00000F0C
			// Note: this type is marked as 'beforefieldinit'.
			static DownloadUrlCreator()
			{
				Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "DownloadUrlCreator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr);
				FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, "url");
				FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, "path");
				FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, 100663311);
				FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_Method_Public_Task_1_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, 100663312);
				FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, 100663313);
				FunctionUnity.DownloadUrlCreator.NativeMethodInfoPtr_CreateFileURL_Private_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, 100663314);
			}

			// Token: 0x06000032 RID: 50 RVA: 0x000025B8 File Offset: 0x000007B8
			public DownloadUrlCreator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000033 RID: 51 RVA: 0x00002DB0 File Offset: 0x00000FB0
			// (set) Token: 0x06000034 RID: 52 RVA: 0x00002DD9 File Offset: 0x00000FD9
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00002E00 File Offset: 0x00001000
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00002E29 File Offset: 0x00001029
			public unsafe string path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000018 RID: 24
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000019 RID: 25
			private static readonly IntPtr NativeFieldInfoPtr_path;

			// Token: 0x0400001A RID: 26
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x0400001B RID: 27
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Task_1_String_PDM_0;

			// Token: 0x0400001C RID: 28
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeMethodInfoPtr_CreateFileURL_Private_Task_1_String_0;

			// Token: 0x02000009 RID: 9
			[ObfuscatedName("Function.FunctionUnity/DownloadUrlCreator/<URL>d__3")]
			public sealed class _URL_d__3 : ValueType
			{
				// Token: 0x06000037 RID: 55 RVA: 0x00002E50 File Offset: 0x00001050
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139992, XrefRangeEnd = 1140027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000038 RID: 56 RVA: 0x00002E98 File Offset: 0x00001098
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140027, XrefRangeEnd = 1140033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000039 RID: 57 RVA: 0x00002EF8 File Offset: 0x000010F8
				// Note: this type is marked as 'beforefieldinit'.
				static _URL_d__3()
				{
					Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, "<URL>d__3");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr);
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, "<>1__state");
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, "<>t__builder");
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, "<>4__this");
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, "<>u__1");
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, 100663315);
					FunctionUnity.DownloadUrlCreator._URL_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr, 100663316);
				}

				// Token: 0x0600003A RID: 58 RVA: 0x00002F9B File Offset: 0x0000119B
				public _URL_d__3(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600003B RID: 59 RVA: 0x00002FA4 File Offset: 0x000011A4
				public _URL_d__3()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._URL_d__3>.NativeClassPtr))
				{
				}

				// Token: 0x1700000D RID: 13
				// (get) Token: 0x0600003C RID: 60 RVA: 0x00002FB8 File Offset: 0x000011B8
				// (set) Token: 0x0600003D RID: 61 RVA: 0x00002FE0 File Offset: 0x000011E0
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x1700000E RID: 14
				// (get) Token: 0x0600003E RID: 62 RVA: 0x00003004 File Offset: 0x00001204
				// (set) Token: 0x0600003F RID: 63 RVA: 0x00003038 File Offset: 0x00001238
				public unsafe AsyncTaskMethodBuilder<string> __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___t__builder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700000F RID: 15
				// (get) Token: 0x06000040 RID: 64 RVA: 0x00003060 File Offset: 0x00001260
				// (set) Token: 0x06000041 RID: 65 RVA: 0x00003094 File Offset: 0x00001294
				public unsafe FunctionUnity.DownloadUrlCreator field_Public_DownloadUrlCreator_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<FunctionUnity.DownloadUrlCreator>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000010 RID: 16
				// (get) Token: 0x06000042 RID: 66 RVA: 0x000030BC File Offset: 0x000012BC
				// (set) Token: 0x06000043 RID: 67 RVA: 0x000030F0 File Offset: 0x000012F0
				public unsafe TaskAwaiter<string> __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___u__1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._URL_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400001E RID: 30
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x0400001F RID: 31
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x04000020 RID: 32
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0;

				// Token: 0x04000021 RID: 33
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x04000022 RID: 34
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x04000023 RID: 35
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}

			// Token: 0x0200000A RID: 10
			[ObfuscatedName("Function.FunctionUnity/DownloadUrlCreator/<CreateFileURL>d__5")]
			public sealed class _CreateFileURL_d__5 : ValueType
			{
				// Token: 0x06000044 RID: 68 RVA: 0x00003118 File Offset: 0x00001318
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140033, XrefRangeEnd = 1140065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000045 RID: 69 RVA: 0x00003160 File Offset: 0x00001360
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140065, XrefRangeEnd = 1140071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06000046 RID: 70 RVA: 0x000031C0 File Offset: 0x000013C0
				// Note: this type is marked as 'beforefieldinit'.
				static _CreateFileURL_d__5()
				{
					Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator>.NativeClassPtr, "<CreateFileURL>d__5");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr);
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, "<>1__state");
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, "<>t__builder");
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, "<>4__this");
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, "<>u__1");
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, 100663317);
					FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr, 100663318);
				}

				// Token: 0x06000047 RID: 71 RVA: 0x00002F9B File Offset: 0x0000119B
				public _CreateFileURL_d__5(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000048 RID: 72 RVA: 0x00003263 File Offset: 0x00001463
				public _CreateFileURL_d__5()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5>.NativeClassPtr))
				{
				}

				// Token: 0x17000011 RID: 17
				// (get) Token: 0x06000049 RID: 73 RVA: 0x00003278 File Offset: 0x00001478
				// (set) Token: 0x0600004A RID: 74 RVA: 0x000032A0 File Offset: 0x000014A0
				public unsafe int field_Public_Int32_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_Int32_0);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
					}
				}

				// Token: 0x17000012 RID: 18
				// (get) Token: 0x0600004B RID: 75 RVA: 0x000032C4 File Offset: 0x000014C4
				// (set) Token: 0x0600004C RID: 76 RVA: 0x000032F8 File Offset: 0x000014F8
				public unsafe AsyncTaskMethodBuilder<string> __t__builder
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___t__builder);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000013 RID: 19
				// (get) Token: 0x0600004D RID: 77 RVA: 0x00003320 File Offset: 0x00001520
				// (set) Token: 0x0600004E RID: 78 RVA: 0x00003354 File Offset: 0x00001554
				public unsafe FunctionUnity.DownloadUrlCreator field_Public_DownloadUrlCreator_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<FunctionUnity.DownloadUrlCreator>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000014 RID: 20
				// (get) Token: 0x0600004F RID: 79 RVA: 0x0000337C File Offset: 0x0000157C
				// (set) Token: 0x06000050 RID: 80 RVA: 0x000033B0 File Offset: 0x000015B0
				public unsafe TaskAwaiter<MemoryStream> __u__1
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___u__1);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MemoryStream>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity.DownloadUrlCreator._CreateFileURL_d__5.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000024 RID: 36
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

				// Token: 0x04000025 RID: 37
				private static readonly IntPtr NativeFieldInfoPtr___t__builder;

				// Token: 0x04000026 RID: 38
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_DownloadUrlCreator_0;

				// Token: 0x04000027 RID: 39
				private static readonly IntPtr NativeFieldInfoPtr___u__1;

				// Token: 0x04000028 RID: 40
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

				// Token: 0x04000029 RID: 41
				private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
			}
		}

		// Token: 0x0200000B RID: 11
		[ObfuscatedName("Function.FunctionUnity/<ToValue>d__1")]
		public sealed class _ToValue_d__1 : ValueType
		{
			// Token: 0x06000051 RID: 81 RVA: 0x000033D8 File Offset: 0x000015D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140110, XrefRangeEnd = 1140156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToValue_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000052 RID: 82 RVA: 0x00003420 File Offset: 0x00001620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140156, XrefRangeEnd = 1140162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToValue_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000053 RID: 83 RVA: 0x00003480 File Offset: 0x00001680
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__1()
			{
				Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "<ToValue>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr);
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "<>1__state");
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "<>t__builder");
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "texture");
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "minUploadSize");
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "<stream>5__2");
				FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, "<>u__1");
				FunctionUnity._ToValue_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, 100663319);
				FunctionUnity._ToValue_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr, 100663320);
			}

			// Token: 0x06000054 RID: 84 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToValue_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000055 RID: 85 RVA: 0x0000354B File Offset: 0x0000174B
			public _ToValue_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity._ToValue_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000056 RID: 86 RVA: 0x00003560 File Offset: 0x00001760
			// (set) Token: 0x06000057 RID: 87 RVA: 0x00003588 File Offset: 0x00001788
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000058 RID: 88 RVA: 0x000035AC File Offset: 0x000017AC
			// (set) Token: 0x06000059 RID: 89 RVA: 0x000035E0 File Offset: 0x000017E0
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600005A RID: 90 RVA: 0x00003608 File Offset: 0x00001808
			// (set) Token: 0x0600005B RID: 91 RVA: 0x0000363C File Offset: 0x0000183C
			public unsafe Texture2D texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600005C RID: 92 RVA: 0x00003664 File Offset: 0x00001864
			// (set) Token: 0x0600005D RID: 93 RVA: 0x0000368C File Offset: 0x0000188C
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600005E RID: 94 RVA: 0x000036B0 File Offset: 0x000018B0
			// (set) Token: 0x0600005F RID: 95 RVA: 0x000036E4 File Offset: 0x000018E4
			public unsafe MemoryStream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000060 RID: 96 RVA: 0x0000370C File Offset: 0x0000190C
			// (set) Token: 0x06000061 RID: 97 RVA: 0x00003740 File Offset: 0x00001940
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__1.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000C RID: 12
		[ObfuscatedName("Function.FunctionUnity/<ToValue>d__2")]
		public sealed class _ToValue_d__2 : ValueType
		{
			// Token: 0x06000062 RID: 98 RVA: 0x00003768 File Offset: 0x00001968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140162, XrefRangeEnd = 1140243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000063 RID: 99 RVA: 0x000037B0 File Offset: 0x000019B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140243, XrefRangeEnd = 1140249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00003810 File Offset: 0x00001A10
			// Note: this type is marked as 'beforefieldinit'.
			static _ToValue_d__2()
			{
				Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "<ToValue>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr);
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "<>1__state");
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "<>t__builder");
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_clip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "clip");
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_minUploadSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "minUploadSize");
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr__stream_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "<stream>5__2");
				FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, "<>u__1");
				FunctionUnity._ToValue_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, 100663321);
				FunctionUnity._ToValue_d__2.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr, 100663322);
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToValue_d__2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000066 RID: 102 RVA: 0x000038DB File Offset: 0x00001ADB
			public _ToValue_d__2()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity._ToValue_d__2>.NativeClassPtr))
			{
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000067 RID: 103 RVA: 0x000038F0 File Offset: 0x00001AF0
			// (set) Token: 0x06000068 RID: 104 RVA: 0x00003918 File Offset: 0x00001B18
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000069 RID: 105 RVA: 0x0000393C File Offset: 0x00001B3C
			// (set) Token: 0x0600006A RID: 106 RVA: 0x00003970 File Offset: 0x00001B70
			public unsafe AsyncTaskMethodBuilder<Value> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003998 File Offset: 0x00001B98
			// (set) Token: 0x0600006C RID: 108 RVA: 0x000039CC File Offset: 0x00001BCC
			public unsafe AudioClip clip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_clip);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_clip), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x0600006D RID: 109 RVA: 0x000039F4 File Offset: 0x00001BF4
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00003A1C File Offset: 0x00001C1C
			public unsafe int minUploadSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_minUploadSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr_minUploadSize)) = value;
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x0600006F RID: 111 RVA: 0x00003A40 File Offset: 0x00001C40
			// (set) Token: 0x06000070 RID: 112 RVA: 0x00003A74 File Offset: 0x00001C74
			public unsafe MemoryStream _stream_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr__stream_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr__stream_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000071 RID: 113 RVA: 0x00003A9C File Offset: 0x00001C9C
			// (set) Token: 0x06000072 RID: 114 RVA: 0x00003AD0 File Offset: 0x00001CD0
			public unsafe TaskAwaiter<Value> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Value>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToValue_d__2.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr_clip;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr_minUploadSize;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeFieldInfoPtr__stream_5__2;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("Function.FunctionUnity/<ToTexture>d__3")]
		public sealed class _ToTexture_d__3 : ValueType
		{
			// Token: 0x06000073 RID: 115 RVA: 0x00003AF8 File Offset: 0x00001CF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140249, XrefRangeEnd = 1140282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToTexture_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00003B40 File Offset: 0x00001D40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140282, XrefRangeEnd = 1140288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToTexture_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00003BA0 File Offset: 0x00001DA0
			// Note: this type is marked as 'beforefieldinit'.
			static _ToTexture_d__3()
			{
				Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "<ToTexture>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr);
				FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, "<>1__state");
				FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, "<>t__builder");
				FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, "value");
				FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, "texture");
				FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, "<>u__1");
				FunctionUnity._ToTexture_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, 100663323);
				FunctionUnity._ToTexture_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr, 100663324);
			}

			// Token: 0x06000076 RID: 118 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToTexture_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00003C57 File Offset: 0x00001E57
			public _ToTexture_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity._ToTexture_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000078 RID: 120 RVA: 0x00003C6C File Offset: 0x00001E6C
			// (set) Token: 0x06000079 RID: 121 RVA: 0x00003C94 File Offset: 0x00001E94
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00003CB8 File Offset: 0x00001EB8
			// (set) Token: 0x0600007B RID: 123 RVA: 0x00003CEC File Offset: 0x00001EEC
			public unsafe AsyncTaskMethodBuilder<Texture2D> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Texture2D>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600007C RID: 124 RVA: 0x00003D14 File Offset: 0x00001F14
			// (set) Token: 0x0600007D RID: 125 RVA: 0x00003D48 File Offset: 0x00001F48
			public unsafe Value value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007E RID: 126 RVA: 0x00003D70 File Offset: 0x00001F70
			// (set) Token: 0x0600007F RID: 127 RVA: 0x00003DA4 File Offset: 0x00001FA4
			public unsafe Texture2D texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000080 RID: 128 RVA: 0x00003DCC File Offset: 0x00001FCC
			// (set) Token: 0x06000081 RID: 129 RVA: 0x00003E00 File Offset: 0x00002000
			public unsafe TaskAwaiter<MemoryStream> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MemoryStream>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToTexture_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("Function.FunctionUnity/<ToAudioClip>d__4")]
		public sealed class _ToAudioClip_d__4 : ValueType
		{
			// Token: 0x06000082 RID: 130 RVA: 0x00003E28 File Offset: 0x00002028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140288, XrefRangeEnd = 1140377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToAudioClip_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00003E70 File Offset: 0x00002070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140377, XrefRangeEnd = 1140383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._ToAudioClip_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00003ED0 File Offset: 0x000020D0
			// Note: this type is marked as 'beforefieldinit'.
			static _ToAudioClip_d__4()
			{
				Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "<ToAudioClip>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr);
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<>1__state");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<>t__builder");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "value");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__urlCreator_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<urlCreator>5__2");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__www_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<www>5__3");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<>u__1");
				FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, "<>u__2");
				FunctionUnity._ToAudioClip_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, 100663325);
				FunctionUnity._ToAudioClip_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr, 100663326);
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00002F9B File Offset: 0x0000119B
			public _ToAudioClip_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000086 RID: 134 RVA: 0x00003FAF File Offset: 0x000021AF
			public _ToAudioClip_d__4()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity._ToAudioClip_d__4>.NativeClassPtr))
			{
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000087 RID: 135 RVA: 0x00003FC4 File Offset: 0x000021C4
			// (set) Token: 0x06000088 RID: 136 RVA: 0x00003FEC File Offset: 0x000021EC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000089 RID: 137 RVA: 0x00004010 File Offset: 0x00002210
			// (set) Token: 0x0600008A RID: 138 RVA: 0x00004044 File Offset: 0x00002244
			public unsafe AsyncTaskMethodBuilder<AudioClip> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<AudioClip>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600008B RID: 139 RVA: 0x0000406C File Offset: 0x0000226C
			// (set) Token: 0x0600008C RID: 140 RVA: 0x000040A0 File Offset: 0x000022A0
			public unsafe Value value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600008D RID: 141 RVA: 0x000040C8 File Offset: 0x000022C8
			// (set) Token: 0x0600008E RID: 142 RVA: 0x000040FC File Offset: 0x000022FC
			public unsafe FunctionUnity.DownloadUrlCreator _urlCreator_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__urlCreator_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FunctionUnity.DownloadUrlCreator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__urlCreator_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600008F RID: 143 RVA: 0x00004124 File Offset: 0x00002324
			// (set) Token: 0x06000090 RID: 144 RVA: 0x00004158 File Offset: 0x00002358
			public unsafe UnityWebRequest _www_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__www_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr__www_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000091 RID: 145 RVA: 0x00004180 File Offset: 0x00002380
			// (set) Token: 0x06000092 RID: 146 RVA: 0x000041B4 File Offset: 0x000023B4
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000093 RID: 147 RVA: 0x000041DC File Offset: 0x000023DC
			// (set) Token: 0x06000094 RID: 148 RVA: 0x00004204 File Offset: 0x00002404
			public unsafe YieldAwaitable.YieldAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._ToAudioClip_d__4.NativeFieldInfoPtr___u__2)) = value;
				}
			}

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeFieldInfoPtr__urlCreator_5__2;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr__www_5__3;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200000F RID: 15
		[ObfuscatedName("Function.FunctionUnity/<StreamingAssetsToAbsolutePath>d__5")]
		public sealed class _StreamingAssetsToAbsolutePath_d__5 : ValueType
		{
			// Token: 0x06000095 RID: 149 RVA: 0x00004228 File Offset: 0x00002428
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140383, XrefRangeEnd = 1140447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000096 RID: 150 RVA: 0x00004270 File Offset: 0x00002470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140447, XrefRangeEnd = 1140453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000097 RID: 151 RVA: 0x000042D0 File Offset: 0x000024D0
			// Note: this type is marked as 'beforefieldinit'.
			static _StreamingAssetsToAbsolutePath_d__5()
			{
				Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FunctionUnity>.NativeClassPtr, "<StreamingAssetsToAbsolutePath>d__5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr);
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "<>1__state");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "<>t__builder");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_relativePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "relativePath");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__persistentPath_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "<persistentPath>5__2");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__request_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "<request>5__3");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, "<>u__1");
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, 100663327);
				FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr, 100663328);
			}

			// Token: 0x06000098 RID: 152 RVA: 0x00002F9B File Offset: 0x0000119B
			public _StreamingAssetsToAbsolutePath_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000099 RID: 153 RVA: 0x0000439B File Offset: 0x0000259B
			public _StreamingAssetsToAbsolutePath_d__5()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FunctionUnity._StreamingAssetsToAbsolutePath_d__5>.NativeClassPtr))
			{
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600009A RID: 154 RVA: 0x000043B0 File Offset: 0x000025B0
			// (set) Token: 0x0600009B RID: 155 RVA: 0x000043D8 File Offset: 0x000025D8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x0600009C RID: 156 RVA: 0x000043FC File Offset: 0x000025FC
			// (set) Token: 0x0600009D RID: 157 RVA: 0x00004430 File Offset: 0x00002630
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x0600009E RID: 158 RVA: 0x00004458 File Offset: 0x00002658
			// (set) Token: 0x0600009F RID: 159 RVA: 0x00004481 File Offset: 0x00002681
			public unsafe string relativePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_relativePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr_relativePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000A0 RID: 160 RVA: 0x000044A8 File Offset: 0x000026A8
			// (set) Token: 0x060000A1 RID: 161 RVA: 0x000044D1 File Offset: 0x000026D1
			public unsafe string _persistentPath_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__persistentPath_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__persistentPath_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000A2 RID: 162 RVA: 0x000044F8 File Offset: 0x000026F8
			// (set) Token: 0x060000A3 RID: 163 RVA: 0x0000452C File Offset: 0x0000272C
			public unsafe UnityWebRequest _request_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__request_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr__request_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004554 File Offset: 0x00002754
			// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000457C File Offset: 0x0000277C
			public unsafe YieldAwaitable.YieldAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___u__1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FunctionUnity._StreamingAssetsToAbsolutePath_d__5.NativeFieldInfoPtr___u__1)) = value;
				}
			}

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr_relativePath;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr__persistentPath_5__2;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr__request_5__3;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
