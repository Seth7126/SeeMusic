using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000067 RID: 103
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExpressionKind")]
	public enum ExpressionKind
	{
		// Token: 0x04000580 RID: 1408
		NoOp,
		// Token: 0x04000581 RID: 1409
		BinaryOp,
		// Token: 0x04000582 RID: 1410
		UnaryOp,
		// Token: 0x04000583 RID: 1411
		Assignment,
		// Token: 0x04000584 RID: 1412
		List,
		// Token: 0x04000585 RID: 1413
		ArrayIndex,
		// Token: 0x04000586 RID: 1414
		Call,
		// Token: 0x04000587 RID: 1415
		Field,
		// Token: 0x04000588 RID: 1416
		Local,
		// Token: 0x04000589 RID: 1417
		Constant,
		// Token: 0x0400058A RID: 1418
		Class,
		// Token: 0x0400058B RID: 1419
		Property,
		// Token: 0x0400058C RID: 1420
		Multi,
		// Token: 0x0400058D RID: 1421
		MultiGet,
		// Token: 0x0400058E RID: 1422
		Wrap,
		// Token: 0x0400058F RID: 1423
		Concat,
		// Token: 0x04000590 RID: 1424
		ArrayInit,
		// Token: 0x04000591 RID: 1425
		Cast,
		// Token: 0x04000592 RID: 1426
		UserDefinedConversion,
		// Token: 0x04000593 RID: 1427
		TypeOf,
		// Token: 0x04000594 RID: 1428
		ZeroInit,
		// Token: 0x04000595 RID: 1429
		UserLogicalOp,
		// Token: 0x04000596 RID: 1430
		MemberGroup,
		// Token: 0x04000597 RID: 1431
		BoundLambda,
		// Token: 0x04000598 RID: 1432
		FieldInfo,
		// Token: 0x04000599 RID: 1433
		MethodInfo,
		// Token: 0x0400059A RID: 1434
		PropertyInfo,
		// Token: 0x0400059B RID: 1435
		NamedArgumentSpecification,
		// Token: 0x0400059C RID: 1436
		ExpressionKindCount,
		// Token: 0x0400059D RID: 1437
		EqualsParam,
		// Token: 0x0400059E RID: 1438
		FirstOp = 29,
		// Token: 0x0400059F RID: 1439
		Compare,
		// Token: 0x040005A0 RID: 1440
		True,
		// Token: 0x040005A1 RID: 1441
		False,
		// Token: 0x040005A2 RID: 1442
		Inc,
		// Token: 0x040005A3 RID: 1443
		Dec,
		// Token: 0x040005A4 RID: 1444
		LogicalNot,
		// Token: 0x040005A5 RID: 1445
		Eq,
		// Token: 0x040005A6 RID: 1446
		RelationalMin = 36,
		// Token: 0x040005A7 RID: 1447
		NotEq,
		// Token: 0x040005A8 RID: 1448
		LessThan,
		// Token: 0x040005A9 RID: 1449
		LessThanOrEqual,
		// Token: 0x040005AA RID: 1450
		GreaterThan,
		// Token: 0x040005AB RID: 1451
		GreaterThanOrEqual,
		// Token: 0x040005AC RID: 1452
		RelationalMax = 41,
		// Token: 0x040005AD RID: 1453
		Add,
		// Token: 0x040005AE RID: 1454
		Subtract,
		// Token: 0x040005AF RID: 1455
		Multiply,
		// Token: 0x040005B0 RID: 1456
		Divide,
		// Token: 0x040005B1 RID: 1457
		Modulo,
		// Token: 0x040005B2 RID: 1458
		Negate,
		// Token: 0x040005B3 RID: 1459
		UnaryPlus,
		// Token: 0x040005B4 RID: 1460
		BitwiseAnd,
		// Token: 0x040005B5 RID: 1461
		BitwiseOr,
		// Token: 0x040005B6 RID: 1462
		BitwiseExclusiveOr,
		// Token: 0x040005B7 RID: 1463
		BitwiseNot,
		// Token: 0x040005B8 RID: 1464
		LeftShirt,
		// Token: 0x040005B9 RID: 1465
		RightShift,
		// Token: 0x040005BA RID: 1466
		LogicalAnd,
		// Token: 0x040005BB RID: 1467
		LogicalOr,
		// Token: 0x040005BC RID: 1468
		Sequence,
		// Token: 0x040005BD RID: 1469
		Save,
		// Token: 0x040005BE RID: 1470
		Swap,
		// Token: 0x040005BF RID: 1471
		Indir,
		// Token: 0x040005C0 RID: 1472
		Addr,
		// Token: 0x040005C1 RID: 1473
		StringEq,
		// Token: 0x040005C2 RID: 1474
		StringNotEq,
		// Token: 0x040005C3 RID: 1475
		DelegateEq,
		// Token: 0x040005C4 RID: 1476
		DelegateNotEq,
		// Token: 0x040005C5 RID: 1477
		DelegateAdd,
		// Token: 0x040005C6 RID: 1478
		DelegateSubtract,
		// Token: 0x040005C7 RID: 1479
		DecimalNegate,
		// Token: 0x040005C8 RID: 1480
		DecimalInc,
		// Token: 0x040005C9 RID: 1481
		DecimalDec,
		// Token: 0x040005CA RID: 1482
		MultiOffset,
		// Token: 0x040005CB RID: 1483
		TypeLimit = 28
	}
}
