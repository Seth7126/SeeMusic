using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x02000111 RID: 273
	public class LazyHelper : Object
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00054A90 File Offset: 0x00052C90
		public unsafe LazyState State
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr_get_State_Internal_get_LazyState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00054AE0 File Offset: 0x00052CE0
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LazyHelper(LazyState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr__ctor_Internal_Void_LazyState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00054B40 File Offset: 0x00052D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1233523, XrefRangeEnd = 1233528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LazyHelper(LazyThreadSafetyMode mode, Exception exception)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr__ctor_Internal_Void_LazyThreadSafetyMode_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00054BB8 File Offset: 0x00052DB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1233562, RefRangeEnd = 1233563, XrefRangeStart = 1233528, XrefRangeEnd = 1233562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr_ThrowException_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00054BFC File Offset: 0x00052DFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1233567, RefRangeEnd = 1233568, XrefRangeStart = 1233563, XrefRangeEnd = 1233567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LazyHelper Create(LazyThreadSafetyMode mode, bool useDefaultConstructor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useDefaultConstructor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr_Create_Internal_Static_LazyHelper_LazyThreadSafetyMode_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr3) : null;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00054C68 File Offset: 0x00052E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1233569, RefRangeEnd = 1233570, XrefRangeStart = 1233568, XrefRangeEnd = 1233569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateViaDefaultConstructor(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LazyHelper.NativeMethodInfoPtr_CreateViaDefaultConstructor_Internal_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x00054CC8 File Offset: 0x00052EC8
		// Note: this type is marked as 'beforefieldinit'.
		static LazyHelper()
		{
			Il2CppClassPointerStore<LazyHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "LazyHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr);
			LazyHelper.NativeFieldInfoPtr_NoneViaConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "NoneViaConstructor");
			LazyHelper.NativeFieldInfoPtr_NoneViaFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "NoneViaFactory");
			LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "PublicationOnlyViaConstructor");
			LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "PublicationOnlyViaFactory");
			LazyHelper.NativeFieldInfoPtr_PublicationOnlyWaitForOtherThreadToPublish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "PublicationOnlyWaitForOtherThreadToPublish");
			LazyHelper.NativeFieldInfoPtr_field_Private_LazyState_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "<State>k__BackingField");
			LazyHelper.NativeFieldInfoPtr__exceptionDispatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, "_exceptionDispatch");
			LazyHelper.NativeMethodInfoPtr_get_State_Internal_get_LazyState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665442);
			LazyHelper.NativeMethodInfoPtr__ctor_Internal_Void_LazyState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665443);
			LazyHelper.NativeMethodInfoPtr__ctor_Internal_Void_LazyThreadSafetyMode_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665444);
			LazyHelper.NativeMethodInfoPtr_ThrowException_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665445);
			LazyHelper.NativeMethodInfoPtr_Create_Internal_Static_LazyHelper_LazyThreadSafetyMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665446);
			LazyHelper.NativeMethodInfoPtr_CreateViaDefaultConstructor_Internal_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyHelper>.NativeClassPtr, 100665447);
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0000215C File Offset: 0x0000035C
		public LazyHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00054DFC File Offset: 0x00052FFC
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x00054E27 File Offset: 0x00053027
		public unsafe static LazyHelper NoneViaConstructor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyHelper.NativeFieldInfoPtr_NoneViaConstructor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyHelper.NativeFieldInfoPtr_NoneViaConstructor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00054E3C File Offset: 0x0005303C
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x00054E67 File Offset: 0x00053067
		public unsafe static LazyHelper NoneViaFactory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyHelper.NativeFieldInfoPtr_NoneViaFactory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyHelper.NativeFieldInfoPtr_NoneViaFactory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00054E7C File Offset: 0x0005307C
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x00054EA7 File Offset: 0x000530A7
		public unsafe static LazyHelper PublicationOnlyViaConstructor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaConstructor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaConstructor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00054EBC File Offset: 0x000530BC
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x00054EE7 File Offset: 0x000530E7
		public unsafe static LazyHelper PublicationOnlyViaFactory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaFactory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyViaFactory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x00054EFC File Offset: 0x000530FC
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x00054F27 File Offset: 0x00053127
		public unsafe static LazyHelper PublicationOnlyWaitForOtherThreadToPublish
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyWaitForOtherThreadToPublish, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LazyHelper>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LazyHelper.NativeFieldInfoPtr_PublicationOnlyWaitForOtherThreadToPublish, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00054F3C File Offset: 0x0005313C
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00054F64 File Offset: 0x00053164
		public unsafe LazyState field_Private_LazyState_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyHelper.NativeFieldInfoPtr_field_Private_LazyState_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyHelper.NativeFieldInfoPtr_field_Private_LazyState_0)) = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00054F88 File Offset: 0x00053188
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00054FBC File Offset: 0x000531BC
		public unsafe ExceptionDispatchInfo _exceptionDispatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyHelper.NativeFieldInfoPtr__exceptionDispatch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LazyHelper.NativeFieldInfoPtr__exceptionDispatch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeFieldInfoPtr_NoneViaConstructor;

		// Token: 0x04000D2C RID: 3372
		private static readonly IntPtr NativeFieldInfoPtr_NoneViaFactory;

		// Token: 0x04000D2D RID: 3373
		private static readonly IntPtr NativeFieldInfoPtr_PublicationOnlyViaConstructor;

		// Token: 0x04000D2E RID: 3374
		private static readonly IntPtr NativeFieldInfoPtr_PublicationOnlyViaFactory;

		// Token: 0x04000D2F RID: 3375
		private static readonly IntPtr NativeFieldInfoPtr_PublicationOnlyWaitForOtherThreadToPublish;

		// Token: 0x04000D30 RID: 3376
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LazyState_0;

		// Token: 0x04000D31 RID: 3377
		private static readonly IntPtr NativeFieldInfoPtr__exceptionDispatch;

		// Token: 0x04000D32 RID: 3378
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Internal_get_LazyState_0;

		// Token: 0x04000D33 RID: 3379
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LazyState_0;

		// Token: 0x04000D34 RID: 3380
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LazyThreadSafetyMode_Exception_0;

		// Token: 0x04000D35 RID: 3381
		private static readonly IntPtr NativeMethodInfoPtr_ThrowException_Internal_Void_0;

		// Token: 0x04000D36 RID: 3382
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_LazyHelper_LazyThreadSafetyMode_Boolean_0;

		// Token: 0x04000D37 RID: 3383
		private static readonly IntPtr NativeMethodInfoPtr_CreateViaDefaultConstructor_Internal_Static_Object_Type_0;
	}
}
