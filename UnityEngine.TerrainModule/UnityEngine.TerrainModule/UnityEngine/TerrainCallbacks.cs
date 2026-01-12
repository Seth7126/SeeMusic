using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000055 RID: 85
	public static class TerrainCallbacks : Object
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00003264 File Offset: 0x00001464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177896, XrefRangeEnd = 1177902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(terrainData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightRegion;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.NativeMethodInfoPtr_InvokeHeightmapChangedCallback_Internal_Static_Void_TerrainData_RectInt_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000032D4 File Offset: 0x000014D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177902, XrefRangeEnd = 1177908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(terrainData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(textureName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texelRegion;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.NativeMethodInfoPtr_InvokeTextureChangedCallback_Internal_Static_Void_TerrainData_String_RectInt_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000335C File Offset: 0x0000155C
		// Note: this type is marked as 'beforefieldinit'.
		static TerrainCallbacks()
		{
			Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine", "TerrainCallbacks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr);
			TerrainCallbacks.NativeFieldInfoPtr_heightmapChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, "heightmapChanged");
			TerrainCallbacks.NativeFieldInfoPtr_textureChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, "textureChanged");
			TerrainCallbacks.NativeMethodInfoPtr_InvokeHeightmapChangedCallback_Internal_Static_Void_TerrainData_RectInt_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, 100663305);
			TerrainCallbacks.NativeMethodInfoPtr_InvokeTextureChangedCallback_Internal_Static_Void_TerrainData_String_RectInt_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, 100663306);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000033DC File Offset: 0x000015DC
		public TerrainCallbacks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000033E8 File Offset: 0x000015E8
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00003413 File Offset: 0x00001613
		public unsafe static TerrainCallbacks.HeightmapChangedCallback heightmapChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TerrainCallbacks.NativeFieldInfoPtr_heightmapChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TerrainCallbacks.HeightmapChangedCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainCallbacks.NativeFieldInfoPtr_heightmapChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00003428 File Offset: 0x00001628
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00003453 File Offset: 0x00001653
		public unsafe static TerrainCallbacks.TextureChangedCallback textureChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TerrainCallbacks.NativeFieldInfoPtr_textureChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TerrainCallbacks.TextureChangedCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainCallbacks.NativeFieldInfoPtr_textureChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00003468 File Offset: 0x00001668
		public static void add_heightmapChanged(TerrainCallbacks.HeightmapChangedCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00003468 File Offset: 0x00001668
		public static void remove_heightmapChanged(TerrainCallbacks.HeightmapChangedCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00003468 File Offset: 0x00001668
		public static void add_textureChanged(TerrainCallbacks.TextureChangedCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00003468 File Offset: 0x00001668
		public static void remove_textureChanged(TerrainCallbacks.TextureChangedCallback value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_heightmapChanged;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_textureChanged;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_InvokeHeightmapChangedCallback_Internal_Static_Void_TerrainData_RectInt_Boolean_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_InvokeTextureChangedCallback_Internal_Static_Void_TerrainData_String_RectInt_Boolean_0;

		// Token: 0x02000056 RID: 86
		public sealed class HeightmapChangedCallback : MulticastDelegate
		{
			// Token: 0x06000125 RID: 293 RVA: 0x00003478 File Offset: 0x00001678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177882, XrefRangeEnd = 1177889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HeightmapChangedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainCallbacks.HeightmapChangedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.HeightmapChangedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000126 RID: 294 RVA: 0x000034F0 File Offset: 0x000016F0
			[CallerCount(0)]
			public unsafe void Invoke(Terrain terrain, RectInt heightRegion, bool synched)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(terrain);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightRegion;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synched;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.HeightmapChangedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_RectInt_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000127 RID: 295 RVA: 0x0000356F File Offset: 0x0000176F
			// Note: this type is marked as 'beforefieldinit'.
			static HeightmapChangedCallback()
			{
				Il2CppClassPointerStore<TerrainCallbacks.HeightmapChangedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, "HeightmapChangedCallback");
				TerrainCallbacks.HeightmapChangedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks.HeightmapChangedCallback>.NativeClassPtr, 100663307);
				TerrainCallbacks.HeightmapChangedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_RectInt_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks.HeightmapChangedCallback>.NativeClassPtr, 100663308);
			}

			// Token: 0x06000128 RID: 296 RVA: 0x000035AD File Offset: 0x000017AD
			public HeightmapChangedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000129 RID: 297 RVA: 0x000035B6 File Offset: 0x000017B6
			public static implicit operator TerrainCallbacks.HeightmapChangedCallback(Action<Terrain, RectInt, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<TerrainCallbacks.HeightmapChangedCallback>(A_0);
			}

			// Token: 0x0600012A RID: 298 RVA: 0x000035BE File Offset: 0x000017BE
			public static TerrainCallbacks.HeightmapChangedCallback operator +(TerrainCallbacks.HeightmapChangedCallback A_0, TerrainCallbacks.HeightmapChangedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TerrainCallbacks.HeightmapChangedCallback>();
			}

			// Token: 0x0600012B RID: 299 RVA: 0x000035CC File Offset: 0x000017CC
			public static TerrainCallbacks.HeightmapChangedCallback operator -(TerrainCallbacks.HeightmapChangedCallback A_0, TerrainCallbacks.HeightmapChangedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TerrainCallbacks.HeightmapChangedCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_RectInt_Boolean_0;
		}

		// Token: 0x02000057 RID: 87
		public sealed class TextureChangedCallback : MulticastDelegate
		{
			// Token: 0x0600012C RID: 300 RVA: 0x000035E0 File Offset: 0x000017E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177889, XrefRangeEnd = 1177896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TextureChangedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainCallbacks.TextureChangedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.TextureChangedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600012D RID: 301 RVA: 0x00003658 File Offset: 0x00001858
			[CallerCount(0)]
			public unsafe void Invoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(terrain);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(textureName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texelRegion;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref synched;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainCallbacks.TextureChangedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_String_RectInt_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600012E RID: 302 RVA: 0x000036EF File Offset: 0x000018EF
			// Note: this type is marked as 'beforefieldinit'.
			static TextureChangedCallback()
			{
				Il2CppClassPointerStore<TerrainCallbacks.TextureChangedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TerrainCallbacks>.NativeClassPtr, "TextureChangedCallback");
				TerrainCallbacks.TextureChangedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks.TextureChangedCallback>.NativeClassPtr, 100663309);
				TerrainCallbacks.TextureChangedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_String_RectInt_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainCallbacks.TextureChangedCallback>.NativeClassPtr, 100663310);
			}

			// Token: 0x0600012F RID: 303 RVA: 0x000035AD File Offset: 0x000017AD
			public TextureChangedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000130 RID: 304 RVA: 0x0000372D File Offset: 0x0000192D
			public static implicit operator TerrainCallbacks.TextureChangedCallback(Action<Terrain, string, RectInt, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<TerrainCallbacks.TextureChangedCallback>(A_0);
			}

			// Token: 0x06000131 RID: 305 RVA: 0x00003735 File Offset: 0x00001935
			public static TerrainCallbacks.TextureChangedCallback operator +(TerrainCallbacks.TextureChangedCallback A_0, TerrainCallbacks.TextureChangedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TerrainCallbacks.TextureChangedCallback>();
			}

			// Token: 0x06000132 RID: 306 RVA: 0x00003743 File Offset: 0x00001943
			public static TerrainCallbacks.TextureChangedCallback operator -(TerrainCallbacks.TextureChangedCallback A_0, TerrainCallbacks.TextureChangedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TerrainCallbacks.TextureChangedCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Terrain_String_RectInt_Boolean_0;
		}
	}
}
