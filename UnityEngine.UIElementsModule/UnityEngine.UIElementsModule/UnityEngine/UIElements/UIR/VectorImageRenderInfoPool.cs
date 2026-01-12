using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000323 RID: 803
	public class VectorImageRenderInfoPool : LinkedPool<VectorImageRenderInfo>
	{
		// Token: 0x06002A95 RID: 10901 RVA: 0x000C7FC0 File Offset: 0x000C61C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667960, XrefRangeEnd = 667992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VectorImageRenderInfoPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VectorImageRenderInfoPool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfoPool.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000C800B File Offset: 0x000C620B
		// Note: this type is marked as 'beforefieldinit'.
		static VectorImageRenderInfoPool()
		{
			Il2CppClassPointerStore<VectorImageRenderInfoPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "VectorImageRenderInfoPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VectorImageRenderInfoPool>.NativeClassPtr);
			VectorImageRenderInfoPool.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfoPool>.NativeClassPtr, 100668152);
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000C8044 File Offset: 0x000C6244
		public VectorImageRenderInfoPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001DC1 RID: 7617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000324 RID: 804
		[ObfuscatedName("UnityEngine.UIElements.UIR.VectorImageRenderInfoPool/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique : Object
		{
			// Token: 0x06002A98 RID: 10904 RVA: 0x000C8050 File Offset: 0x000C6250
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002A99 RID: 10905 RVA: 0x000C809C File Offset: 0x000C629C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667953, XrefRangeEnd = 667959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VectorImageRenderInfo __ctor_b__0_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_VectorImageRenderInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VectorImageRenderInfo>(intPtr3) : null;
			}

			// Token: 0x06002A9A RID: 10906 RVA: 0x000C80F4 File Offset: 0x000C62F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 667959, XrefRangeEnd = 667960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__0_1(VectorImageRenderInfo vectorImageInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(vectorImageInfo);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_VectorImageRenderInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002A9B RID: 10907 RVA: 0x000C8150 File Offset: 0x000C6350
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique()
			{
				Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VectorImageRenderInfoPool>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr);
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, "<>9");
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, "<>9__0_0");
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, "<>9__0_1");
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, 100668154);
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr___ctor_b__0_0_Internal_VectorImageRenderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, 100668155);
				VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_VectorImageRenderInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>.NativeClassPtr, 100668156);
			}

			// Token: 0x06002A9C RID: 10908 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D4E RID: 3406
			// (get) Token: 0x06002A9D RID: 10909 RVA: 0x000C81F4 File Offset: 0x000C63F4
			// (set) Token: 0x06002A9E RID: 10910 RVA: 0x000C821F File Offset: 0x000C641F
			public unsafe static VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D4F RID: 3407
			// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000C8234 File Offset: 0x000C6434
			// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x000C825F File Offset: 0x000C645F
			public unsafe static Func<VectorImageRenderInfo> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<VectorImageRenderInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D50 RID: 3408
			// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000C8274 File Offset: 0x000C6474
			// (set) Token: 0x06002AA2 RID: 10914 RVA: 0x000C829F File Offset: 0x000C649F
			public unsafe static Action<VectorImageRenderInfo> __9__0_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VectorImageRenderInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VectorImageRenderInfoPool.ObjectCompilerGeneratedNPrivateSealedObFu1VeAc1VeUnique.NativeFieldInfoPtr___9__0_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001DC2 RID: 7618
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001DC3 RID: 7619
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x04001DC4 RID: 7620
			private static readonly IntPtr NativeFieldInfoPtr___9__0_1;

			// Token: 0x04001DC5 RID: 7621
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001DC6 RID: 7622
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_0_Internal_VectorImageRenderInfo_0;

			// Token: 0x04001DC7 RID: 7623
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_1_Internal_Void_VectorImageRenderInfo_0;
		}

		// Token: 0x02000325 RID: 805
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
