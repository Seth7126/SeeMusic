using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005AE RID: 1454
	public sealed class UnhandledExceptionHandler : Object
	{
		// Token: 0x06001E0B RID: 7691 RVA: 0x00060760 File Offset: 0x0005E960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810306, XrefRangeEnd = 810324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterUECatcher()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionHandler.NativeMethodInfoPtr_RegisterUECatcher_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x00060793 File Offset: 0x0005E993
		// Note: this type is marked as 'beforefieldinit'.
		static UnhandledExceptionHandler()
		{
			Il2CppClassPointerStore<UnhandledExceptionHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "UnhandledExceptionHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnhandledExceptionHandler>.NativeClassPtr);
			UnhandledExceptionHandler.NativeMethodInfoPtr_RegisterUECatcher_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionHandler>.NativeClassPtr, 100665504);
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x000039F2 File Offset: 0x00001BF2
		public UnhandledExceptionHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012CB RID: 4811
		private static readonly IntPtr NativeMethodInfoPtr_RegisterUECatcher_Private_Static_Void_0;

		// Token: 0x020005AF RID: 1455
		[ObfuscatedName("UnityEngine.UnhandledExceptionHandler/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnUnique : Object
		{
			// Token: 0x06001E0E RID: 7694 RVA: 0x000607CC File Offset: 0x0005E9CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E0F RID: 7695 RVA: 0x00060818 File Offset: 0x0005EA18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810289, XrefRangeEnd = 810306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RegisterUECatcher_b__0_0(Object sender, UnhandledExceptionEventArgs e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeMethodInfoPtr__RegisterUECatcher_b__0_0_Internal_Void_Object_UnhandledExceptionEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E10 RID: 7696 RVA: 0x0006088C File Offset: 0x0005EA8C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnUnique()
			{
				Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnhandledExceptionHandler>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr);
				UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr, "<>9");
				UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr, "<>9__0_0");
				UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr, 100665506);
				UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeMethodInfoPtr__RegisterUECatcher_b__0_0_Internal_Void_Object_UnhandledExceptionEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>.NativeClassPtr, 100665507);
			}

			// Token: 0x06001E11 RID: 7697 RVA: 0x000039F2 File Offset: 0x00001BF2
			public ObjectCompilerGeneratedNPrivateSealedObUnUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700044F RID: 1103
			// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00060908 File Offset: 0x0005EB08
			// (set) Token: 0x06001E13 RID: 7699 RVA: 0x00060933 File Offset: 0x0005EB33
			public unsafe static UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000450 RID: 1104
			// (get) Token: 0x06001E14 RID: 7700 RVA: 0x00060948 File Offset: 0x0005EB48
			// (set) Token: 0x06001E15 RID: 7701 RVA: 0x00060973 File Offset: 0x0005EB73
			public unsafe static UnhandledExceptionEventHandler __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnhandledExceptionEventHandler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnhandledExceptionHandler.ObjectCompilerGeneratedNPrivateSealedObUnUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040012CC RID: 4812
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040012CD RID: 4813
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x040012CE RID: 4814
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040012CF RID: 4815
			private static readonly IntPtr NativeMethodInfoPtr__RegisterUECatcher_b__0_0_Internal_Void_Object_UnhandledExceptionEventArgs_0;
		}

		// Token: 0x020005B0 RID: 1456
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
