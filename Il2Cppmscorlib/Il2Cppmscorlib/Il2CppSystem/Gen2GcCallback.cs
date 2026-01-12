using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.ConstrainedExecution;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem
{
	// Token: 0x020000E4 RID: 228
	public sealed class Gen2GcCallback : CriticalFinalizerObject
	{
		// Token: 0x06000BF6 RID: 3062 RVA: 0x000472CC File Offset: 0x000454CC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Gen2GcCallback()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gen2GcCallback.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00047318 File Offset: 0x00045518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227166, XrefRangeEnd = 1227172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(Func<Object, bool> callback, Object targetObj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gen2GcCallback.NativeMethodInfoPtr_Register_Public_Static_Void_Func_2_Object_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0004737C File Offset: 0x0004557C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227172, XrefRangeEnd = 1227174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(Func<Object, bool> callback, Object targetObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gen2GcCallback.NativeMethodInfoPtr_Setup_Private_Void_Func_2_Object_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000473F0 File Offset: 0x000455F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227174, XrefRangeEnd = 1227189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gen2GcCallback.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00047434 File Offset: 0x00045634
		// Note: this type is marked as 'beforefieldinit'.
		static Gen2GcCallback()
		{
			Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Gen2GcCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr);
			Gen2GcCallback.NativeFieldInfoPtr__callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, "_callback");
			Gen2GcCallback.NativeFieldInfoPtr__weakTargetObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, "_weakTargetObj");
			Gen2GcCallback.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, 100665093);
			Gen2GcCallback.NativeMethodInfoPtr_Register_Public_Static_Void_Func_2_Object_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, 100665094);
			Gen2GcCallback.NativeMethodInfoPtr_Setup_Private_Void_Func_2_Object_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, 100665095);
			Gen2GcCallback.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gen2GcCallback>.NativeClassPtr, 100665096);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000474DC File Offset: 0x000456DC
		public Gen2GcCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x000474E8 File Offset: 0x000456E8
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0004751C File Offset: 0x0004571C
		public unsafe Func<Object, bool> _callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gen2GcCallback.NativeFieldInfoPtr__callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gen2GcCallback.NativeFieldInfoPtr__callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00047544 File Offset: 0x00045744
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0004756C File Offset: 0x0004576C
		public unsafe GCHandle _weakTargetObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gen2GcCallback.NativeFieldInfoPtr__weakTargetObj);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gen2GcCallback.NativeFieldInfoPtr__weakTargetObj)) = value;
			}
		}

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeFieldInfoPtr__callback;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeFieldInfoPtr__weakTargetObj;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_Func_2_Object_Boolean_Object_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Private_Void_Func_2_Object_Boolean_Object_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
