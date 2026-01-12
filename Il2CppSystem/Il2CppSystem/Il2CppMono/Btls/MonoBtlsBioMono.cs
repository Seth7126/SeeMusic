using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppMono.Btls
{
	// Token: 0x0200006C RID: 108
	public class MonoBtlsBioMono : MonoBtlsBio
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x00014B24 File Offset: 0x00012D24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562875, RefRangeEnd = 562876, XrefRangeStart = 562816, XrefRangeEnd = 562875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsBioMono(IMonoBtlsBioMono backend)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(backend);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr__ctor_Public_Void_IMonoBtlsBioMono_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00014B88 File Offset: 0x00012D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562876, XrefRangeEnd = 562878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_bio_mono_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_mono_btls_bio_mono_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00014BCC File Offset: 0x00012DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562878, XrefRangeEnd = 562880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_bio_mono_initialize(IntPtr handle, IntPtr instance, IntPtr readFunc, IntPtr writeFunc, IntPtr controlFunc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readFunc;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeFunc;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlFunc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_mono_btls_bio_mono_initialize_Private_Static_Void_IntPtr_IntPtr_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00014C60 File Offset: 0x00012E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562880, XrefRangeEnd = 562883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long Control(MonoBtlsBioMono.ControlCommand command, long arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref command;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_Control_Private_Int64_ControlCommand_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00014CD8 File Offset: 0x00012ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562883, XrefRangeEnd = 562893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int OnRead(IntPtr data, int dataLength, out int wantMore)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &wantMore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_OnRead_Private_Int32_IntPtr_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00014D64 File Offset: 0x00012F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562893, XrefRangeEnd = 562911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OnRead(IntPtr instance, IntPtr data, int dataLength, out int wantMore)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &wantMore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_OnRead_Private_Static_Int32_IntPtr_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00014DF4 File Offset: 0x00012FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562911, XrefRangeEnd = 562921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int OnWrite(IntPtr data, int dataLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref data;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_OnWrite_Private_Int32_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00014E6C File Offset: 0x0001306C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562921, XrefRangeEnd = 562939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int OnWrite(IntPtr instance, IntPtr data, int dataLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_OnWrite_Private_Static_Int32_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00014EE8 File Offset: 0x000130E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562939, XrefRangeEnd = 562949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Control(IntPtr instance, MonoBtlsBioMono.ControlCommand command, long arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref command;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.NativeMethodInfoPtr_Control_Private_Static_Int64_IntPtr_ControlCommand_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00014F64 File Offset: 0x00013164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562949, XrefRangeEnd = 562956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsBioMono.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00014FB4 File Offset: 0x000131B4
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsBioMono()
		{
			Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsBioMono");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr);
			MonoBtlsBioMono.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "handle");
			MonoBtlsBioMono.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "instance");
			MonoBtlsBioMono.NativeFieldInfoPtr_readFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "readFunc");
			MonoBtlsBioMono.NativeFieldInfoPtr_writeFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "writeFunc");
			MonoBtlsBioMono.NativeFieldInfoPtr_controlFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "controlFunc");
			MonoBtlsBioMono.NativeFieldInfoPtr_readFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "readFuncPtr");
			MonoBtlsBioMono.NativeFieldInfoPtr_writeFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "writeFuncPtr");
			MonoBtlsBioMono.NativeFieldInfoPtr_controlFuncPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "controlFuncPtr");
			MonoBtlsBioMono.NativeFieldInfoPtr_backend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "backend");
			MonoBtlsBioMono.NativeMethodInfoPtr__ctor_Public_Void_IMonoBtlsBioMono_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663692);
			MonoBtlsBioMono.NativeMethodInfoPtr_mono_btls_bio_mono_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663693);
			MonoBtlsBioMono.NativeMethodInfoPtr_mono_btls_bio_mono_initialize_Private_Static_Void_IntPtr_IntPtr_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663694);
			MonoBtlsBioMono.NativeMethodInfoPtr_Control_Private_Int64_ControlCommand_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663695);
			MonoBtlsBioMono.NativeMethodInfoPtr_OnRead_Private_Int32_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663696);
			MonoBtlsBioMono.NativeMethodInfoPtr_OnRead_Private_Static_Int32_IntPtr_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663697);
			MonoBtlsBioMono.NativeMethodInfoPtr_OnWrite_Private_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663698);
			MonoBtlsBioMono.NativeMethodInfoPtr_OnWrite_Private_Static_Int32_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663699);
			MonoBtlsBioMono.NativeMethodInfoPtr_Control_Private_Static_Int64_IntPtr_ControlCommand_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663700);
			MonoBtlsBioMono.NativeMethodInfoPtr_Close_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, 100663701);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000148B4 File Offset: 0x00012AB4
		public MonoBtlsBioMono(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00015160 File Offset: 0x00013360
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00015188 File Offset: 0x00013388
		public new unsafe GCHandle handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_handle)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000151AC File Offset: 0x000133AC
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x000151D4 File Offset: 0x000133D4
		public unsafe IntPtr instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_instance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_instance)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x000151F8 File Offset: 0x000133F8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0001522C File Offset: 0x0001342C
		public unsafe MonoBtlsBioMono.BioReadFunc readFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_readFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsBioMono.BioReadFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_readFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00015254 File Offset: 0x00013454
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00015288 File Offset: 0x00013488
		public unsafe MonoBtlsBioMono.BioWriteFunc writeFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_writeFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsBioMono.BioWriteFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_writeFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x000152B0 File Offset: 0x000134B0
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x000152E4 File Offset: 0x000134E4
		public unsafe MonoBtlsBioMono.BioControlFunc controlFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_controlFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoBtlsBioMono.BioControlFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_controlFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0001530C File Offset: 0x0001350C
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00015334 File Offset: 0x00013534
		public unsafe IntPtr readFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_readFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_readFuncPtr)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00015358 File Offset: 0x00013558
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00015380 File Offset: 0x00013580
		public unsafe IntPtr writeFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_writeFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_writeFuncPtr)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x000153A4 File Offset: 0x000135A4
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x000153CC File Offset: 0x000135CC
		public unsafe IntPtr controlFuncPtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_controlFuncPtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_controlFuncPtr)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x000153F0 File Offset: 0x000135F0
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00015424 File Offset: 0x00013624
		public unsafe IMonoBtlsBioMono backend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_backend);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMonoBtlsBioMono>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoBtlsBioMono.NativeFieldInfoPtr_backend), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_readFunc;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_writeFunc;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_controlFunc;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_readFuncPtr;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_writeFuncPtr;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_controlFuncPtr;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_backend;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMonoBtlsBioMono_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_bio_mono_new_Private_Static_IntPtr_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_bio_mono_initialize_Private_Static_Void_IntPtr_IntPtr_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_Control_Private_Int64_ControlCommand_Int64_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_OnRead_Private_Int32_IntPtr_Int32_byref_Int32_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_OnRead_Private_Static_Int32_IntPtr_IntPtr_Int32_byref_Int32_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_OnWrite_Private_Int32_IntPtr_Int32_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_OnWrite_Private_Static_Int32_IntPtr_IntPtr_Int32_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_Control_Private_Static_Int64_IntPtr_ControlCommand_Int64_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_Close_Protected_Virtual_Void_0;

		// Token: 0x0200006D RID: 109
		public enum ControlCommand
		{
			// Token: 0x040002AD RID: 685
			Flush = 1
		}

		// Token: 0x0200006E RID: 110
		public sealed class BioReadFunc : MulticastDelegate
		{
			// Token: 0x06000407 RID: 1031 RVA: 0x0001544C File Offset: 0x0001364C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562798, XrefRangeEnd = 562804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BioReadFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBioMono.BioReadFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioReadFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x000154C4 File Offset: 0x000136C4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Invoke(IntPtr bio, IntPtr data, int dataLength, out int wantMore)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bio;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &wantMore;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioReadFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x00015560 File Offset: 0x00013760
			// Note: this type is marked as 'beforefieldinit'.
			static BioReadFunc()
			{
				Il2CppClassPointerStore<MonoBtlsBioMono.BioReadFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "BioReadFunc");
				MonoBtlsBioMono.BioReadFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioReadFunc>.NativeClassPtr, 100663702);
				MonoBtlsBioMono.BioReadFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioReadFunc>.NativeClassPtr, 100663703);
			}

			// Token: 0x0600040A RID: 1034 RVA: 0x00003A93 File Offset: 0x00001C93
			public BioReadFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040002AE RID: 686
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040002AF RID: 687
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_byref_Int32_0;
		}

		// Token: 0x0200006F RID: 111
		public sealed class BioWriteFunc : MulticastDelegate
		{
			// Token: 0x0600040B RID: 1035 RVA: 0x000155A0 File Offset: 0x000137A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562804, XrefRangeEnd = 562810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BioWriteFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBioMono.BioWriteFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioWriteFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x00015618 File Offset: 0x00013818
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr bio, IntPtr data, int dataLength)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bio;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioWriteFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600040D RID: 1037 RVA: 0x000156A0 File Offset: 0x000138A0
			// Note: this type is marked as 'beforefieldinit'.
			static BioWriteFunc()
			{
				Il2CppClassPointerStore<MonoBtlsBioMono.BioWriteFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "BioWriteFunc");
				MonoBtlsBioMono.BioWriteFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioWriteFunc>.NativeClassPtr, 100663704);
				MonoBtlsBioMono.BioWriteFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioWriteFunc>.NativeClassPtr, 100663705);
			}

			// Token: 0x0600040E RID: 1038 RVA: 0x00003A93 File Offset: 0x00001C93
			public BioWriteFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x000156DE File Offset: 0x000138DE
			public static implicit operator MonoBtlsBioMono.BioWriteFunc(Func<IntPtr, IntPtr, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsBioMono.BioWriteFunc>(A_0);
			}

			// Token: 0x06000410 RID: 1040 RVA: 0x000156E6 File Offset: 0x000138E6
			public static MonoBtlsBioMono.BioWriteFunc operator +(MonoBtlsBioMono.BioWriteFunc A_0, MonoBtlsBioMono.BioWriteFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsBioMono.BioWriteFunc>();
			}

			// Token: 0x06000411 RID: 1041 RVA: 0x000156F4 File Offset: 0x000138F4
			public static MonoBtlsBioMono.BioWriteFunc operator -(MonoBtlsBioMono.BioWriteFunc A_0, MonoBtlsBioMono.BioWriteFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsBioMono.BioWriteFunc>();
				}
				return delegate2;
			}

			// Token: 0x040002B0 RID: 688
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040002B1 RID: 689
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_IntPtr_Int32_0;
		}

		// Token: 0x02000070 RID: 112
		public sealed class BioControlFunc : MulticastDelegate
		{
			// Token: 0x06000412 RID: 1042 RVA: 0x00015708 File Offset: 0x00013908
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562810, XrefRangeEnd = 562816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BioControlFunc(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBioMono.BioControlFunc>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioControlFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000413 RID: 1043 RVA: 0x00015780 File Offset: 0x00013980
			[CallerCount(0)]
			public unsafe long Invoke(IntPtr bio, MonoBtlsBioMono.ControlCommand command, long arg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bio;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref command;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMono.BioControlFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_IntPtr_ControlCommand_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000414 RID: 1044 RVA: 0x00015808 File Offset: 0x00013A08
			// Note: this type is marked as 'beforefieldinit'.
			static BioControlFunc()
			{
				Il2CppClassPointerStore<MonoBtlsBioMono.BioControlFunc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsBioMono>.NativeClassPtr, "BioControlFunc");
				MonoBtlsBioMono.BioControlFunc.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioControlFunc>.NativeClassPtr, 100663706);
				MonoBtlsBioMono.BioControlFunc.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_IntPtr_ControlCommand_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMono.BioControlFunc>.NativeClassPtr, 100663707);
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x00003A93 File Offset: 0x00001C93
			public BioControlFunc(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x00015846 File Offset: 0x00013A46
			public static implicit operator MonoBtlsBioMono.BioControlFunc(Func<IntPtr, MonoBtlsBioMono.ControlCommand, long, long> A_0)
			{
				return DelegateSupport.ConvertDelegate<MonoBtlsBioMono.BioControlFunc>(A_0);
			}

			// Token: 0x06000417 RID: 1047 RVA: 0x0001584E File Offset: 0x00013A4E
			public static MonoBtlsBioMono.BioControlFunc operator +(MonoBtlsBioMono.BioControlFunc A_0, MonoBtlsBioMono.BioControlFunc A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MonoBtlsBioMono.BioControlFunc>();
			}

			// Token: 0x06000418 RID: 1048 RVA: 0x0001585C File Offset: 0x00013A5C
			public static MonoBtlsBioMono.BioControlFunc operator -(MonoBtlsBioMono.BioControlFunc A_0, MonoBtlsBioMono.BioControlFunc A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MonoBtlsBioMono.BioControlFunc>();
				}
				return delegate2;
			}

			// Token: 0x040002B2 RID: 690
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040002B3 RID: 691
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int64_IntPtr_ControlCommand_Int64_0;
		}
	}
}
