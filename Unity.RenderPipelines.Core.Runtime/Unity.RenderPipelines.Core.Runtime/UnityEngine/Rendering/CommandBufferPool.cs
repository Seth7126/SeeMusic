using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200007A RID: 122
	public static class CommandBufferPool : Object
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x000220C0 File Offset: 0x000202C0
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 927980, RefRangeEnd = 928027, XrefRangeStart = 927970, XrefRangeEnd = 927980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CommandBuffer Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferPool.NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr3) : null;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00022108 File Offset: 0x00020308
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 928035, RefRangeEnd = 928039, XrefRangeStart = 928027, XrefRangeEnd = 928035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CommandBuffer Get(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferPool.NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00022168 File Offset: 0x00020368
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 928068, RefRangeEnd = 928115, XrefRangeStart = 928039, XrefRangeEnd = 928068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(CommandBuffer buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferPool.NativeMethodInfoPtr_Release_Public_Static_Void_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000221B4 File Offset: 0x000203B4
		// Note: this type is marked as 'beforefieldinit'.
		static CommandBufferPool()
		{
			Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CommandBufferPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr);
			CommandBufferPool.NativeFieldInfoPtr_s_BufferPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr, "s_BufferPool");
			CommandBufferPool.NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr, 100663973);
			CommandBufferPool.NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr, 100663974);
			CommandBufferPool.NativeMethodInfoPtr_Release_Public_Static_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr, 100663975);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public CommandBufferPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00022234 File Offset: 0x00020434
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x0002225F File Offset: 0x0002045F
		public unsafe static ObjectPool<CommandBuffer> s_BufferPool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CommandBufferPool.NativeFieldInfoPtr_s_BufferPool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<CommandBuffer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CommandBufferPool.NativeFieldInfoPtr_s_BufferPool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeFieldInfoPtr_s_BufferPool;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_CommandBuffer_String_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_CommandBuffer_0;

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("UnityEngine.Rendering.CommandBufferPool/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000751 RID: 1873 RVA: 0x00022274 File Offset: 0x00020474
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000752 RID: 1874 RVA: 0x000222C0 File Offset: 0x000204C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927968, XrefRangeEnd = 927970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__4_0(CommandBuffer x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000753 RID: 1875 RVA: 0x0002231C File Offset: 0x0002051C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CommandBufferPool>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663978);
				CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663979);
			}

			// Token: 0x06000754 RID: 1876 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000220 RID: 544
			// (get) Token: 0x06000755 RID: 1877 RVA: 0x00022384 File Offset: 0x00020584
			// (set) Token: 0x06000756 RID: 1878 RVA: 0x000223AF File Offset: 0x000205AF
			public unsafe static CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CommandBufferPool.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000521 RID: 1313
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000522 RID: 1314
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000523 RID: 1315
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_CommandBuffer_0;
		}
	}
}
