using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public class AssetBundle : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183803, XrefRangeEnd = 1183807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssetBundle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundle.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183809, RefRangeEnd = 1183810, XrefRangeStart = 1183807, XrefRangeEnd = 1183809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AssetBundleCreateRequest LoadFromFileAsync_Internal(string path, uint crc, ulong offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundle.NativeMethodInfoPtr_LoadFromFileAsync_Internal_Internal_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr3) : null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002120 File Offset: 0x00000320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183809, RefRangeEnd = 1183810, XrefRangeStart = 1183809, XrefRangeEnd = 1183810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AssetBundleCreateRequest LoadFromFileAsync(string path, uint crc, ulong offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundle.NativeMethodInfoPtr_LoadFromFileAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr3) : null;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021A4 File Offset: 0x000003A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183812, RefRangeEnd = 1183813, XrefRangeStart = 1183810, XrefRangeEnd = 1183812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundle.NativeMethodInfoPtr_LoadFromFile_Internal_Internal_Static_AssetBundle_String_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr3) : null;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002228 File Offset: 0x00000428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183812, RefRangeEnd = 1183813, XrefRangeStart = 1183812, XrefRangeEnd = 1183813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AssetBundle LoadFromFile(string path, uint crc, ulong offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssetBundle.NativeMethodInfoPtr_LoadFromFile_Public_Static_AssetBundle_String_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr3) : null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022AC File Offset: 0x000004AC
		// Note: this type is marked as 'beforefieldinit'.
		static AssetBundle()
		{
			Il2CppClassPointerStore<AssetBundle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AssetBundleModule.dll", "UnityEngine", "AssetBundle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr);
			AssetBundle.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr, 100663297);
			AssetBundle.NativeMethodInfoPtr_LoadFromFileAsync_Internal_Internal_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr, 100663298);
			AssetBundle.NativeMethodInfoPtr_LoadFromFileAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr, 100663299);
			AssetBundle.NativeMethodInfoPtr_LoadFromFile_Internal_Internal_Static_AssetBundle_String_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr, 100663300);
			AssetBundle.NativeMethodInfoPtr_LoadFromFile_Public_Static_AssetBundle_String_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssetBundle>.NativeClassPtr, 100663301);
			AssetBundle.returnMainAssetDelegateField = IL2CPP.ResolveICall<AssetBundle.returnMainAssetDelegate>("UnityEngine.AssetBundle::returnMainAsset");
			AssetBundle.UnloadAllAssetBundlesDelegateField = IL2CPP.ResolveICall<AssetBundle.UnloadAllAssetBundlesDelegate>("UnityEngine.AssetBundle::UnloadAllAssetBundles");
			AssetBundle.GetAllLoadedAssetBundles_NativeDelegateField = IL2CPP.ResolveICall<AssetBundle.GetAllLoadedAssetBundles_NativeDelegate>("UnityEngine.AssetBundle::GetAllLoadedAssetBundles_Native");
			AssetBundle.LoadFromMemoryAsync_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadFromMemoryAsync_InternalDelegate>("UnityEngine.AssetBundle::LoadFromMemoryAsync_Internal");
			AssetBundle.LoadFromMemory_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadFromMemory_InternalDelegate>("UnityEngine.AssetBundle::LoadFromMemory_Internal");
			AssetBundle.LoadFromStreamAsyncInternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadFromStreamAsyncInternalDelegate>("UnityEngine.AssetBundle::LoadFromStreamAsyncInternal");
			AssetBundle.LoadFromStreamInternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadFromStreamInternalDelegate>("UnityEngine.AssetBundle::LoadFromStreamInternal");
			AssetBundle.get_isStreamedSceneAssetBundleDelegateField = IL2CPP.ResolveICall<AssetBundle.get_isStreamedSceneAssetBundleDelegate>("UnityEngine.AssetBundle::get_isStreamedSceneAssetBundle");
			AssetBundle.ContainsDelegateField = IL2CPP.ResolveICall<AssetBundle.ContainsDelegate>("UnityEngine.AssetBundle::Contains");
			AssetBundle.LoadAsset_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadAsset_InternalDelegate>("UnityEngine.AssetBundle::LoadAsset_Internal");
			AssetBundle.LoadAssetAsync_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadAssetAsync_InternalDelegate>("UnityEngine.AssetBundle::LoadAssetAsync_Internal");
			AssetBundle.UnloadDelegateField = IL2CPP.ResolveICall<AssetBundle.UnloadDelegate>("UnityEngine.AssetBundle::Unload");
			AssetBundle.UnloadAsyncDelegateField = IL2CPP.ResolveICall<AssetBundle.UnloadAsyncDelegate>("UnityEngine.AssetBundle::UnloadAsync");
			AssetBundle.GetAllAssetNamesDelegateField = IL2CPP.ResolveICall<AssetBundle.GetAllAssetNamesDelegate>("UnityEngine.AssetBundle::GetAllAssetNames");
			AssetBundle.GetAllScenePathsDelegateField = IL2CPP.ResolveICall<AssetBundle.GetAllScenePathsDelegate>("UnityEngine.AssetBundle::GetAllScenePaths");
			AssetBundle.LoadAssetWithSubAssets_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadAssetWithSubAssets_InternalDelegate>("UnityEngine.AssetBundle::LoadAssetWithSubAssets_Internal");
			AssetBundle.LoadAssetWithSubAssetsAsync_InternalDelegateField = IL2CPP.ResolveICall<AssetBundle.LoadAssetWithSubAssetsAsync_InternalDelegate>("UnityEngine.AssetBundle::LoadAssetWithSubAssetsAsync_Internal");
			AssetBundle.RecompressAssetBundleAsync_Internal_InjectedDelegateField = IL2CPP.ResolveICall<AssetBundle.RecompressAssetBundleAsync_Internal_InjectedDelegate>("UnityEngine.AssetBundle::RecompressAssetBundleAsync_Internal_Injected");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000244E File Offset: 0x0000064E
		public AssetBundle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002458 File Offset: 0x00000658
		public Object mainAsset
		{
			get
			{
				return AssetBundle.returnMainAsset(this);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002470 File Offset: 0x00000670
		public static Object returnMainAsset(AssetBundle bundle)
		{
			IntPtr intPtr = AssetBundle.returnMainAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtr(bundle));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000024A8 File Offset: 0x000006A8
		public static void UnloadAllAssetBundles(bool unloadAllObjects)
		{
			AssetBundle.UnloadAllAssetBundlesDelegateField(unloadAllObjects);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000024B8 File Offset: 0x000006B8
		public static Il2CppReferenceArray<AssetBundle> GetAllLoadedAssetBundles_Native()
		{
			IntPtr intPtr = AssetBundle.GetAllLoadedAssetBundles_NativeDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AssetBundle>>(intPtr2) : null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000024E8 File Offset: 0x000006E8
		public static IEnumerable<AssetBundle> GetAllLoadedAssetBundles()
		{
			return AssetBundle.GetAllLoadedAssetBundles_Native();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002500 File Offset: 0x00000700
		public static AssetBundleCreateRequest LoadFromFileAsync(string path)
		{
			return AssetBundle.LoadFromFileAsync_Internal(path, 0U, 0UL);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000251C File Offset: 0x0000071C
		public static AssetBundleCreateRequest LoadFromFileAsync(string path, uint crc)
		{
			return AssetBundle.LoadFromFileAsync_Internal(path, crc, 0UL);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002538 File Offset: 0x00000738
		public static AssetBundle LoadFromFile(string path)
		{
			return AssetBundle.LoadFromFile_Internal(path, 0U, 0UL);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002554 File Offset: 0x00000754
		public static AssetBundle LoadFromFile(string path, uint crc)
		{
			return AssetBundle.LoadFromFile_Internal(path, crc, 0UL);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002570 File Offset: 0x00000770
		public static AssetBundleCreateRequest LoadFromMemoryAsync_Internal(Il2CppStructArray<byte> binary, uint crc)
		{
			IntPtr intPtr = AssetBundle.LoadFromMemoryAsync_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(binary), crc);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr2) : null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025AC File Offset: 0x000007AC
		public static AssetBundleCreateRequest LoadFromMemoryAsync(Il2CppStructArray<byte> binary)
		{
			return AssetBundle.LoadFromMemoryAsync_Internal(binary, 0U);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000025C8 File Offset: 0x000007C8
		public static AssetBundleCreateRequest LoadFromMemoryAsync(Il2CppStructArray<byte> binary, uint crc)
		{
			return AssetBundle.LoadFromMemoryAsync_Internal(binary, crc);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025E4 File Offset: 0x000007E4
		public static AssetBundle LoadFromMemory_Internal(Il2CppStructArray<byte> binary, uint crc)
		{
			IntPtr intPtr = AssetBundle.LoadFromMemory_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(binary), crc);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr2) : null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002620 File Offset: 0x00000820
		public static AssetBundle LoadFromMemory(Il2CppStructArray<byte> binary)
		{
			return AssetBundle.LoadFromMemory_Internal(binary, 0U);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000263C File Offset: 0x0000083C
		public static AssetBundle LoadFromMemory(Il2CppStructArray<byte> binary, uint crc)
		{
			return AssetBundle.LoadFromMemory_Internal(binary, crc);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002658 File Offset: 0x00000858
		public static void ValidateLoadFromStream(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("ManagedStream object must be non-null", "stream");
			}
			bool flag2 = !stream.CanRead;
			if (flag2)
			{
				throw new ArgumentException("ManagedStream object must be readable (stream.CanRead must return true)", "stream");
			}
			bool flag3 = !stream.CanSeek;
			if (flag3)
			{
				throw new ArgumentException("ManagedStream object must be seekable (stream.CanSeek must return true)", "stream");
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000026B8 File Offset: 0x000008B8
		public static AssetBundleCreateRequest LoadFromStreamAsync(Stream stream, uint crc, uint managedReadBufferSize)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamAsyncInternal(stream, crc, managedReadBufferSize);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026DC File Offset: 0x000008DC
		public static AssetBundleCreateRequest LoadFromStreamAsync(Stream stream, uint crc)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamAsyncInternal(stream, crc, 0U);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002700 File Offset: 0x00000900
		public static AssetBundleCreateRequest LoadFromStreamAsync(Stream stream)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamAsyncInternal(stream, 0U, 0U);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002724 File Offset: 0x00000924
		public static AssetBundle LoadFromStream(Stream stream, uint crc, uint managedReadBufferSize)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamInternal(stream, crc, managedReadBufferSize);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002748 File Offset: 0x00000948
		public static AssetBundle LoadFromStream(Stream stream, uint crc)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamInternal(stream, crc, 0U);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000276C File Offset: 0x0000096C
		public static AssetBundle LoadFromStream(Stream stream)
		{
			AssetBundle.ValidateLoadFromStream(stream);
			return AssetBundle.LoadFromStreamInternal(stream, 0U, 0U);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002790 File Offset: 0x00000990
		public static AssetBundleCreateRequest LoadFromStreamAsyncInternal(Stream stream, uint crc, uint managedReadBufferSize)
		{
			IntPtr intPtr = AssetBundle.LoadFromStreamAsyncInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(stream), crc, managedReadBufferSize);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr2) : null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000027D0 File Offset: 0x000009D0
		public static AssetBundle LoadFromStreamInternal(Stream stream, uint crc, uint managedReadBufferSize)
		{
			IntPtr intPtr = AssetBundle.LoadFromStreamInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(stream), crc, managedReadBufferSize);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr2) : null;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002810 File Offset: 0x00000A10
		public bool isStreamedSceneAssetBundle
		{
			get
			{
				return AssetBundle.get_isStreamedSceneAssetBundleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002822 File Offset: 0x00000A22
		public bool Contains(string name)
		{
			return AssetBundle.ContainsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002840 File Offset: 0x00000A40
		public Object Load(string name)
		{
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002854 File Offset: 0x00000A54
		public Object Load<T>(string name)
		{
			return null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002868 File Offset: 0x00000A68
		public Object Load(string name, Type type)
		{
			return null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000287C File Offset: 0x00000A7C
		public AssetBundleRequest LoadAsync(string name, Type type)
		{
			return null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002890 File Offset: 0x00000A90
		public Il2CppReferenceArray<Object> LoadAll(Type type)
		{
			return null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000028A4 File Offset: 0x00000AA4
		public Il2CppReferenceArray<Object> LoadAll()
		{
			return null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000028B8 File Offset: 0x00000AB8
		public Object LoadAsset(string name)
		{
			return this.LoadAsset(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000028DC File Offset: 0x00000ADC
		public Object LoadAsset(string name, Type type)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new NullReferenceException("The input asset name cannot be null.");
			}
			bool flag2 = name.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("The input asset name cannot be empty.");
			}
			bool flag3 = type == null;
			if (flag3)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAsset_Internal(name, type);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002938 File Offset: 0x00000B38
		public Object LoadAsset_Internal(string name, Type type)
		{
			IntPtr intPtr = AssetBundle.LoadAsset_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002980 File Offset: 0x00000B80
		public AssetBundleRequest LoadAssetAsync(string name)
		{
			return this.LoadAssetAsync(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000029A4 File Offset: 0x00000BA4
		public AssetBundleRequest LoadAssetAsync<T>(string name)
		{
			return this.LoadAssetAsync(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000029C8 File Offset: 0x00000BC8
		public AssetBundleRequest LoadAssetAsync(string name, Type type)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new NullReferenceException("The input asset name cannot be null.");
			}
			bool flag2 = name.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("The input asset name cannot be empty.");
			}
			bool flag3 = type == null;
			if (flag3)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAssetAsync_Internal(name, type);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002A24 File Offset: 0x00000C24
		public Il2CppReferenceArray<Object> LoadAssetWithSubAssets(string name)
		{
			return this.LoadAssetWithSubAssets(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002A48 File Offset: 0x00000C48
		public Il2CppReferenceArray<Object> LoadAssetWithSubAssets(string name, Type type)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new NullReferenceException("The input asset name cannot be null.");
			}
			bool flag2 = name.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("The input asset name cannot be empty.");
			}
			bool flag3 = type == null;
			if (flag3)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAssetWithSubAssets_Internal(name, type);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002AA4 File Offset: 0x00000CA4
		public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name)
		{
			return this.LoadAssetWithSubAssetsAsync(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public AssetBundleRequest LoadAssetWithSubAssetsAsync<T>(string name)
		{
			return this.LoadAssetWithSubAssetsAsync(name, Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002AEC File Offset: 0x00000CEC
		public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name, Type type)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new NullReferenceException("The input asset name cannot be null.");
			}
			bool flag2 = name.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("The input asset name cannot be empty.");
			}
			bool flag3 = type == null;
			if (flag3)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAssetWithSubAssetsAsync_Internal(name, type);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002B48 File Offset: 0x00000D48
		public Il2CppReferenceArray<Object> LoadAllAssets()
		{
			return this.LoadAllAssets(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002B6C File Offset: 0x00000D6C
		public Il2CppReferenceArray<Object> LoadAllAssets(Type type)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAssetWithSubAssets_Internal("", type);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public AssetBundleRequest LoadAllAssetsAsync()
		{
			return this.LoadAllAssetsAsync(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public AssetBundleRequest LoadAllAssetsAsync<T>()
		{
			return this.LoadAllAssetsAsync(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002BE8 File Offset: 0x00000DE8
		public AssetBundleRequest LoadAllAssetsAsync(Type type)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new NullReferenceException("The input type cannot be null.");
			}
			return this.LoadAssetWithSubAssetsAsync_Internal("", type);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002C1C File Offset: 0x00000E1C
		public Il2CppStringArray AllAssetNames()
		{
			return this.GetAllAssetNames();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002C34 File Offset: 0x00000E34
		public AssetBundleRequest LoadAssetAsync_Internal(string name, Type type)
		{
			IntPtr intPtr = AssetBundle.LoadAssetAsync_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr2) : null;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002C7B File Offset: 0x00000E7B
		public void Unload(bool unloadAllLoadedObjects)
		{
			AssetBundle.UnloadDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), unloadAllLoadedObjects);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002C94 File Offset: 0x00000E94
		public AsyncOperation UnloadAsync(bool unloadAllLoadedObjects)
		{
			IntPtr intPtr = AssetBundle.UnloadAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), unloadAllLoadedObjects);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncOperation>(intPtr2) : null;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002CD0 File Offset: 0x00000ED0
		public Il2CppStringArray GetAllAssetNames()
		{
			IntPtr intPtr = AssetBundle.GetAllAssetNamesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002D08 File Offset: 0x00000F08
		public Il2CppStringArray GetAllScenePaths()
		{
			IntPtr intPtr = AssetBundle.GetAllScenePathsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002D40 File Offset: 0x00000F40
		public Il2CppReferenceArray<Object> LoadAssetWithSubAssets_Internal(string name, Type type)
		{
			IntPtr intPtr = AssetBundle.LoadAssetWithSubAssets_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002D88 File Offset: 0x00000F88
		public AssetBundleRequest LoadAssetWithSubAssetsAsync_Internal(string name, Type type)
		{
			IntPtr intPtr = AssetBundle.LoadAssetWithSubAssetsAsync_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(type));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundleRequest>(intPtr2) : null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002DD0 File Offset: 0x00000FD0
		public static AssetBundleRecompressOperation RecompressAssetBundleAsync(string inputPath, string outputPath, BuildCompression method, [Optional] uint expectedCRC, [Optional] ThreadPriority priority)
		{
			return AssetBundle.RecompressAssetBundleAsync_Internal(inputPath, outputPath, method, expectedCRC, priority);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002DED File Offset: 0x00000FED
		public static AssetBundleRecompressOperation RecompressAssetBundleAsync_Internal(string inputPath, string outputPath, BuildCompression method, uint expectedCRC, ThreadPriority priority)
		{
			return AssetBundle.RecompressAssetBundleAsync_Internal_Injected(inputPath, outputPath, ref method, expectedCRC, priority);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002DFC File Offset: 0x00000FFC
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002E13 File Offset: 0x00001013
		public static uint memoryBudgetKB
		{
			get
			{
				return AssetBundleLoadingCache.memoryBudgetKB;
			}
			set
			{
				AssetBundleLoadingCache.memoryBudgetKB = value;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002E20 File Offset: 0x00001020
		public static AssetBundleRecompressOperation RecompressAssetBundleAsync_Internal_Injected(string inputPath, string outputPath, ref BuildCompression method, uint expectedCRC, ThreadPriority priority)
		{
			IntPtr intPtr = AssetBundle.RecompressAssetBundleAsync_Internal_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(inputPath), IL2CPP.ManagedStringToIl2Cpp(outputPath), ref method, expectedCRC, priority);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetBundleRecompressOperation>(intPtr2) : null;
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromFileAsync_Internal_Internal_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromFileAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_UInt64_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromFile_Internal_Internal_Static_AssetBundle_String_UInt32_UInt64_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_LoadFromFile_Public_Static_AssetBundle_String_UInt32_UInt64_0;

		// Token: 0x04000006 RID: 6
		private static readonly AssetBundle.returnMainAssetDelegate returnMainAssetDelegateField;

		// Token: 0x04000007 RID: 7
		private static readonly AssetBundle.UnloadAllAssetBundlesDelegate UnloadAllAssetBundlesDelegateField;

		// Token: 0x04000008 RID: 8
		private static readonly AssetBundle.GetAllLoadedAssetBundles_NativeDelegate GetAllLoadedAssetBundles_NativeDelegateField;

		// Token: 0x04000009 RID: 9
		private static readonly AssetBundle.LoadFromMemoryAsync_InternalDelegate LoadFromMemoryAsync_InternalDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly AssetBundle.LoadFromMemory_InternalDelegate LoadFromMemory_InternalDelegateField;

		// Token: 0x0400000B RID: 11
		private static readonly AssetBundle.LoadFromStreamAsyncInternalDelegate LoadFromStreamAsyncInternalDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly AssetBundle.LoadFromStreamInternalDelegate LoadFromStreamInternalDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly AssetBundle.get_isStreamedSceneAssetBundleDelegate get_isStreamedSceneAssetBundleDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly AssetBundle.ContainsDelegate ContainsDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly AssetBundle.LoadAsset_InternalDelegate LoadAsset_InternalDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly AssetBundle.LoadAssetAsync_InternalDelegate LoadAssetAsync_InternalDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly AssetBundle.UnloadDelegate UnloadDelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly AssetBundle.UnloadAsyncDelegate UnloadAsyncDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly AssetBundle.GetAllAssetNamesDelegate GetAllAssetNamesDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly AssetBundle.GetAllScenePathsDelegate GetAllScenePathsDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly AssetBundle.LoadAssetWithSubAssets_InternalDelegate LoadAssetWithSubAssets_InternalDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly AssetBundle.LoadAssetWithSubAssetsAsync_InternalDelegate LoadAssetWithSubAssetsAsync_InternalDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly AssetBundle.RecompressAssetBundleAsync_Internal_InjectedDelegate RecompressAssetBundleAsync_Internal_InjectedDelegateField;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000046 RID: 70
		private delegate IntPtr returnMainAssetDelegate(IntPtr bundle);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000048 RID: 72
		private delegate void UnloadAllAssetBundlesDelegate(bool unloadAllObjects);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600004A RID: 74
		private delegate IntPtr GetAllLoadedAssetBundles_NativeDelegate();

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600004C RID: 76
		private delegate IntPtr LoadFromMemoryAsync_InternalDelegate(IntPtr binary, uint crc);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600004E RID: 78
		private delegate IntPtr LoadFromMemory_InternalDelegate(IntPtr binary, uint crc);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate IntPtr LoadFromStreamAsyncInternalDelegate(IntPtr stream, uint crc, uint managedReadBufferSize);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000052 RID: 82
		private delegate IntPtr LoadFromStreamInternalDelegate(IntPtr stream, uint crc, uint managedReadBufferSize);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000054 RID: 84
		private delegate bool get_isStreamedSceneAssetBundleDelegate(IntPtr @this);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate bool ContainsDelegate(IntPtr @this, IntPtr name);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate IntPtr LoadAsset_InternalDelegate(IntPtr @this, IntPtr name, IntPtr type);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate IntPtr LoadAssetAsync_InternalDelegate(IntPtr @this, IntPtr name, IntPtr type);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate void UnloadDelegate(IntPtr @this, bool unloadAllLoadedObjects);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate IntPtr UnloadAsyncDelegate(IntPtr @this, bool unloadAllLoadedObjects);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000060 RID: 96
		private delegate IntPtr GetAllAssetNamesDelegate(IntPtr @this);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000062 RID: 98
		private delegate IntPtr GetAllScenePathsDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000064 RID: 100
		private delegate IntPtr LoadAssetWithSubAssets_InternalDelegate(IntPtr @this, IntPtr name, IntPtr type);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000066 RID: 102
		private delegate IntPtr LoadAssetWithSubAssetsAsync_InternalDelegate(IntPtr @this, IntPtr name, IntPtr type);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000068 RID: 104
		private delegate IntPtr RecompressAssetBundleAsync_Internal_InjectedDelegate(IntPtr inputPath, IntPtr outputPath, IntPtr method, uint expectedCRC, ThreadPriority priority);
	}
}
