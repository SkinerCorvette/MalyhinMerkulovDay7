-- MySQL dump 10.13  Distrib 8.0.36, for Win64 (x86_64)
--
-- Host: cfif31.ru    Database: ISPr25-21_MalykhinID_day7
-- ------------------------------------------------------
-- Server version	8.0.45-0ubuntu0.24.04.1

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `comments`
--

DROP TABLE IF EXISTS `comments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `comments` (
  `idcomments` int NOT NULL AUTO_INCREMENT,
  `message` varchar(45) NOT NULL,
  `masterID` int NOT NULL,
  `requestID` int NOT NULL,
  PRIMARY KEY (`idcomments`),
  KEY `fctu_idx` (`masterID`),
  KEY `fctr_idx` (`requestID`),
  CONSTRAINT `fctr` FOREIGN KEY (`requestID`) REFERENCES `request` (`idRequest`),
  CONSTRAINT `fctu` FOREIGN KEY (`masterID`) REFERENCES `users` (`idusers`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `comments`
--

LOCK TABLES `comments` WRITE;
/*!40000 ALTER TABLE `comments` DISABLE KEYS */;
INSERT INTO `comments` VALUES (1,'Всё сделаем!',2,1),(2,'Всё сделаем!',3,2),(3,'Починим в момент.',3,3),(4,'Все сделаем нормас будет',2,7),(5,'Не парься зафурычит все',2,1);
/*!40000 ALTER TABLE `comments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `request`
--

DROP TABLE IF EXISTS `request`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `request` (
  `idRequest` int NOT NULL AUTO_INCREMENT,
  `startDate` date NOT NULL,
  `completionDate` date DEFAULT NULL,
  `climateTechTypeID` int NOT NULL,
  `climateTechModel` varchar(45) NOT NULL,
  `problemDescryption` text NOT NULL,
  `requestStatusID` int NOT NULL,
  `repairParts` varchar(45) DEFAULT NULL,
  `masterID` int DEFAULT NULL,
  `clientID` int NOT NULL,
  PRIMARY KEY (`idRequest`),
  KEY `typetech_idx` (`climateTechTypeID`),
  KEY `status_idx` (`requestStatusID`),
  KEY `master_idx` (`masterID`),
  KEY `client_idx` (`clientID`),
  CONSTRAINT `client` FOREIGN KEY (`clientID`) REFERENCES `users` (`idusers`),
  CONSTRAINT `master` FOREIGN KEY (`masterID`) REFERENCES `users` (`idusers`),
  CONSTRAINT `status` FOREIGN KEY (`requestStatusID`) REFERENCES `requeststatus` (`idrequestStatus`),
  CONSTRAINT `typetech` FOREIGN KEY (`climateTechTypeID`) REFERENCES `techtype` (`idtechtype`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `request`
--

LOCK TABLES `request` WRITE;
/*!40000 ALTER TABLE `request` DISABLE KEYS */;
INSERT INTO `request` VALUES (1,'2023-06-06',NULL,1,'TCL TAC-12CHSA/TPG-W белый','Не охлаждает воздух',2,NULL,2,7),(2,'2023-05-05',NULL,1,'Electrolux EACS/I-09HAT/N3_21Y белый','Выключается сам по себе',2,NULL,3,8),(3,'2022-07-07','2023-01-01',2,'Xiaomi Smart Humidifier 2','Пар имеет неприятный запах',3,NULL,3,9),(4,'2023-08-02',NULL,2,'Polaris PUH 2300 WIFI IQ Home','Увлажнитель воздуха продолжает работать при предельном снижении уровня воды',1,NULL,NULL,8),(5,'2023-08-02',NULL,3,'Ballu BAHD-1250','Не работает',1,'Болты и гвозди',3,9),(6,'2026-03-12',NULL,1,'Кондер','Не охлаждает',1,'Клей',NULL,10),(7,'2026-03-12',NULL,1,'Жестянка','Гудит жестко',1,NULL,2,11);
/*!40000 ALTER TABLE `request` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `requeststatus`
--

DROP TABLE IF EXISTS `requeststatus`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `requeststatus` (
  `idrequestStatus` int NOT NULL AUTO_INCREMENT,
  `StatusName` varchar(45) NOT NULL,
  PRIMARY KEY (`idrequestStatus`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `requeststatus`
--

LOCK TABLES `requeststatus` WRITE;
/*!40000 ALTER TABLE `requeststatus` DISABLE KEYS */;
INSERT INTO `requeststatus` VALUES (1,'Новая заявка'),(2,'В процессе ремонта'),(3,'Готова к выдаче');
/*!40000 ALTER TABLE `requeststatus` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `role`
--

DROP TABLE IF EXISTS `role`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `role` (
  `idRole` int NOT NULL AUTO_INCREMENT,
  `RoleName` varchar(45) NOT NULL,
  PRIMARY KEY (`idRole`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `role`
--

LOCK TABLES `role` WRITE;
/*!40000 ALTER TABLE `role` DISABLE KEYS */;
INSERT INTO `role` VALUES (1,'Менеджер'),(2,'Специалист'),(3,'Заказчик'),(4,'Оператор');
/*!40000 ALTER TABLE `role` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `techtype`
--

DROP TABLE IF EXISTS `techtype`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `techtype` (
  `idtechtype` int NOT NULL AUTO_INCREMENT,
  `techTypeName` varchar(45) NOT NULL,
  PRIMARY KEY (`idtechtype`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `techtype`
--

LOCK TABLES `techtype` WRITE;
/*!40000 ALTER TABLE `techtype` DISABLE KEYS */;
INSERT INTO `techtype` VALUES (1,'Кондиционер'),(2,'Увлажнитель воздуха'),(3,'Сушилка для рук');
/*!40000 ALTER TABLE `techtype` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `idusers` int NOT NULL AUTO_INCREMENT,
  `surname` varchar(45) NOT NULL,
  `name` varchar(45) NOT NULL,
  `lastname` varchar(45) NOT NULL,
  `phone` bigint NOT NULL,
  `login` varchar(45) NOT NULL,
  `password` varchar(45) NOT NULL,
  `roleID` int NOT NULL,
  PRIMARY KEY (`idusers`),
  KEY `to role_idx` (`roleID`),
  CONSTRAINT `to role` FOREIGN KEY (`roleID`) REFERENCES `role` (`idRole`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Широков','Василий','Матвеевич',89219567849,'login6','pass6',2),(2,'Кудрявцева','Ева','Ивановна',89219567841,'login7','pass7',2),(3,'Гончарова','Ульяна','Ярославовна',89219567842,'login8','pass8',2),(4,'Гусева','Виктория','Данииловна',89219567843,'login9','pass9',2),(5,'Баранов','Артём','Юрьевич',89210563128,'login1','pass1',1),(6,'Овчинников','Фёдор','Никитич',89990563748,'login4','pass4',2),(7,'Петров','Никита','Артёмович',89994563847,'login5','pass5',2),(8,'Ковалева','Софья','Владимировна',89535078985,'login2','pass2',3),(9,'Кузнецов','Сергей','Матвеевич',89210673849,'login3','pass3',3),(10,'Беспалова','Екатерина','Даниэльевна',89219567844,'login10','pass10',3),(11,'1','1','1',1,'1','1',3);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-03-13 11:14:03
